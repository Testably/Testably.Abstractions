using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.Testing.Statistics;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.FileSystem;

internal partial class FileSystemWatcherMock
{
	/// <summary>
	///     Simulated bytes per message to calculate the size of the channel relative to the
	///     <see cref="InternalBufferSize" />.
	/// </summary>
	private const int BytesPerMessage = 128;

	/// <summary>
	///     The default limit of the inotify queue (<c>/proc/sys/fs/inotify/max_queued_events</c>, see inotify(7)),
	///     which overflows on Linux before .NET 11 instead of a buffer of <see cref="InternalBufferSize" />.
	/// </summary>
	private const int InotifyMaxQueuedEvents = 16384;

	/// <summary>
	///     How long the Linux watcher before .NET 11 waits for another change before it reports a move out of the
	///     watched directory, see <see cref="HoldsMoveOutBack" />.
	/// </summary>
	/// <remarks>
	///     The runtime polls inotify for 2 ms, because "community research showed that a few milliseconds was enough
	///     to allow the vast majority of MOVED_TO events that were going to show up to actually arrive":
	///     https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.Linux.cs#L700-L733
	/// </remarks>
	private static readonly TimeSpan MoveOutPollTimeout = TimeSpan.FromMilliseconds(2);

#if NET9_0_OR_GREATER
	private readonly Lock _cancellationLock = new();
#else
	private readonly object _cancellationLock = new();
#endif
	private CancellationTokenSource? _cancellationTokenSource;
	private IDisposable? _changeHandler;
	private readonly MockFileSystem _fileSystem;

	/// <summary>
	///     The .NET Framework starts only one read when <see cref="WaitForChanged(WatcherChangeTypes, int)" /> enables
	///     a disabled watcher (<c>runOnce</c>), so it misses every change after the first read.
	/// </summary>
	private bool _readsOnce;

	/// <inheritdoc cref="IFileSystemEntity.FileSystem" />
	public IFileSystem FileSystem => _fileSystem;

	internal static FileSystemWatcherMock New(MockFileSystem fileSystem)
		=> new(fileSystem);

	internal static FileSystemWatcherMock New(MockFileSystem fileSystem, string path)
		=> new(fileSystem, path);

	internal static FileSystemWatcherMock New(MockFileSystem fileSystem, string path, string filter)
		=> new(fileSystem, path, filter);

	private void FinalizeDispose()
	{
		// There is no unmanaged handle to release: the change registration keeps the watcher reachable while it is
		// running, so the finalizer only runs when the watcher is already stopped.
	}

	private void RestartForInternalBufferSize()
		=> Restart();

	private void StartRaisingEvents()
	{
		if (IsSuspended())
		{
			_enabled = true;

			return;
		}

		if (_changeHandler != null)
		{
			return;
		}

		if (_directory.Length == 0)
		{
			FailToStartWithoutPath();

			return;
		}

		if (!_fileSystem.Directory.Exists(_directory)
		    || !TryResolveLinks(_directory, out IStorageLocation? watchedTarget))
		{
			FailToStartOnMissingDirectory();

			return;
		}

		CancellationTokenSource cancellationTokenSource = new();
		_cancellationTokenSource = cancellationTokenSource;

		Channel<QueuedChange> channel = CreateBuffer();
		ChannelWriter<QueuedChange> writer = channel.Writer;
		ChannelReader<QueuedChange> reader = channel.Reader;
		CancellationToken token = cancellationTokenSource.Token;
		string fullPath = GetNormalizedFullPath(_directory);
		string targetPath = GetNormalizedFullPath(watchedTarget.FullPath);
		Session session = new(fullPath, token)
		{
			ReadsOnce = _readsOnce,
			LinkTarget = string.Equals(fullPath, targetPath, _fileSystem.Execute.StringComparisonMode)
				? null
				: targetPath,
		};

		IDisposable changeHandler = _fileSystem.Notify.OnEvent(
			change =>
			{
				if (session.LinkTarget != null && IsWatchedDirectoryRemoval(change, fullPath))
				{
					// The real watcher holds the target of the link, so removing the link itself does not affect it.
					return;
				}

				if (IsMovedWithAncestor(change))
				{
					return;
				}

				ChangeDescription c = MapFromLinkTarget(change, session.LinkTarget, fullPath);

				string location = session.WatchedLocation;
				c = MapFromMovedOutDirectories(session, c, location, out MovedOutDirectory? reportedBy);
				MovedOutDirectory? movedOut = null;
				Removal removal;
				if (IsWatchedDirectoryRemoval(c, location))
				{
					if (c.ChangeType == WatcherChangeTypes.Renamed && FollowsMovedDirectory())
					{
						// The platform raises no event for the move, so it must not take a place in the buffer.
						FollowWatchedDirectory(session, GetNormalizedFullPath(c.Path));
						return;
					}

					removal = Removal.WatchedDirectory;
				}
				else if (TryGetLocationAfterParentMove(c, session.LinkTarget ?? location, out string? movedLocation))
				{
					if (_fileSystem.Execute.IsLinux)
					{
						FollowWatchedDirectory(session, movedLocation);
					}

					if (!ReportsParentMoveAsRemoval())
					{
						return;
					}

					removal = Removal.ParentMove;
				}
				// No platform reports a change of the watched directory itself, not even its recreation.
				else if (!IsWatchedDirectory(c.Path, location) && IsInWatchedPath(c, location))
				{
					if ((_notifyFilters & change.NotifyFilters) == 0)
					{
#if !FEATURE_FILESYSTEMWATCHER_LINUX_ENDS_WATCH_OF_MOVED_OUT_DIRECTORY
						KeepWatchOnMovedOutDirectory(session, c, location);
#endif
						return;
					}

					removal = Removal.None;
#if FEATURE_FILESYSTEMWATCHER_LINUX_ENDS_WATCH_OF_MOVED_OUT_DIRECTORY
					EndWatchOfMovedOutDirectories(session);
#endif
					movedOut = KeepWatchOnMovedOutDirectory(session, c, location);
				}
				else
				{
					return;
				}

				Enqueue(session, writer, c, location, removal, reportedBy, movedOut);
			}, change => (_notifyFilters & change.NotifyFilters) != 0
			             || FollowsUnreportedDirectoryChange(change)
			             || IsWatchedDirectoryRemoval(
				             MapFromLinkTarget(change, session.LinkTarget, fullPath), session.WatchedLocation)
			             || TryGetLocationAfterParentMove(change, session.LinkTarget ?? session.WatchedLocation, out _)
		);
		_changeHandler = changeHandler;

		_enabled = true;

		_ = RunDelivery(
			async () =>
			{
				try
				{
					while (await reader.WaitToReadAsync(token).ConfigureAwait(false))
					{
						while (!token.IsCancellationRequested)
						{
							NextDelivery next = TakeNext(session, reader, out QueuedChange? queued);
							if (next == NextDelivery.None)
							{
								break;
							}

							if (next == NextDelivery.AwaitAfterMoveOut)
							{
								if (!await WaitForChangeAfterMoveOut(reader, token).ConfigureAwait(false)
								    && ReleaseHeldMoveOut(session) is { } moveOut)
								{
									Deliver(session, moveOut, changeHandler, cancellationTokenSource);
								}
							}
							else if (next == NextDelivery.Overflow)
							{
								DeliverOverflow(changeHandler, cancellationTokenSource);
							}
							else if (queued is { } change)
							{
								Deliver(session, change, changeHandler, cancellationTokenSource);
							}
						}
					}
				}
				catch (OperationCanceledException) when (token.IsCancellationRequested)
				{
					// Stopped while waiting for events
				}
				catch (Exception exception)
				{
					StopSession(changeHandler, cancellationTokenSource);
					OnHandlerException(exception);
				}
				finally
				{
					cancellationTokenSource.Cancel();
					channel.Writer.TryComplete();

					while (reader.TryRead(out _))
					{
						// Drain and ignore any remaining items so that Reader.Completion can complete deterministically
					}

					_ = channel.Reader.Completion.ContinueWith(
						_ =>
						{
							lock (_cancellationLock)
							{
								cancellationTokenSource.Dispose();
							}
						}, CancellationToken.None
					);
				}
			}, token
		);
	}

	/// <summary>
	///     Delivers a queued change of the <paramref name="session" />, or stops the session when the change removes
	///     the watched directory.
	/// </summary>
	private void Deliver(Session session, QueuedChange queued, IDisposable changeHandler,
		CancellationTokenSource cancellationTokenSource)
	{
		if (queued.ReportedBy?.IsRemoved == true)
		{
			// The runtime ignores the pending events of a watch it removed.
			return;
		}

		RemoveWatchOfReportedMoveOut(session, queued);
		ChangeDescription c = queued.Change;
		session.FullPath = queued.Location;
		if (IsWatchedDirectoryRemoval(c, session.FullPath))
		{
			if (!StopsOnWatchedDirectoryRemoval(session, c, queued.FailsPendingRead, out Exception? error))
			{
				return;
			}

			StopSession(changeHandler, cancellationTokenSource);
			if (error != null)
			{
				OnError(new ErrorEventArgs(error));
			}

			if (_fileSystem.Execute.IsNetFramework && queued.FailsPendingRead)
			{
				// .NET Framework disables the watcher only after the Error event, so this also
				// stops a session that the Error handler started.
				StopRaisingEvents();
			}
		}
		else if (queued.Removal == Removal.ParentMove)
		{
			// Only queued where the platform reports the parent move as a removal.
			StopSession(changeHandler, cancellationTokenSource);
			OnError(new ErrorEventArgs(CreateWatchedDirectoryDeletedOrMovedException(GetMacWatchedPath(session))));
		}
		else
		{
			NotifyChange(session, c);
		}
	}

	/// <summary>
	///     Writes the <paramref name="changeDescription" /> into the buffer, unless the platform loses it.
	/// </summary>
	private void Enqueue(Session session, ChannelWriter<QueuedChange> writer, ChangeDescription changeDescription,
		string location, Removal removal, MovedOutDirectory? reportedBy, MovedOutDirectory? movedOut)
	{
		lock (session.SyncRoot)
		{
			if (session.PendingRemoval != null)
			{
				return;
			}

			// The first change completes the pending read, so a removal after it only fails starting the next read.
			bool failsPendingRead = session is { IsReadPending: true, ReadChanges: 0 };
			QueuedChange change = new(changeDescription, location, removal, failsPendingRead, reportedBy, movedOut);
			if (removal != Removal.None &&(ReadsInBatches() || ReportsRemovalBeforeQueuedChanges()))
			{
				session.PendingRemoval = change;
				// Wakes up a delivery that waits for changes; a full buffer means that the delivery is busy anyway.
				writer.TryWrite(change);
				return;
			}

			if (session.Overflowed)
			{
				return;
			}

			if (!writer.TryWrite(change))
			{
				session.Overflowed = true;
				return;
			}

			if (session.IsReadPending)
			{
				session.ReadChanges++;
			}
		}
	}

	/// <summary>
	///     Takes what the delivery reports next: a queued change, a removal of the watched directory or an overflow.
	/// </summary>
	private NextDelivery TakeNext(Session session, ChannelReader<QueuedChange> reader, out QueuedChange? queued)
	{
		lock (session.SyncRoot)
		{
			if (ReadsInBatches())
			{
				return TakeNextFromRead(session, reader, out queued);
			}

			queued = null;
			if (session.PendingRemoval != null)
			{
				queued = session.PendingRemoval;
				session.PendingRemoval = null;
				return NextDelivery.Change;
			}

			if (session.HeldMoveOut is { } heldMoveOut)
			{
				return TakeAfterHeldMoveOut(session, heldMoveOut, reader, out queued);
			}

			if (session.Overflowed && reader.Count == 0)
			{
				return NextDelivery.Overflow;
			}

			if (!reader.TryRead(out queued))
			{
				return NextDelivery.None;
			}

			if (HoldsMoveOutBack(queued))
			{
				QueuedChange moveOut = queued;
				session.HeldMoveOut = moveOut;
				return TakeAfterHeldMoveOut(session, moveOut, reader, out queued);
			}

			return NextDelivery.Change;
		}
	}

	/// <summary>
	///     The next change decides about the held back move out: the removal of the watched directory is a change of
	///     the watched directory itself, which the watcher ignores before it reports the held back move, so the move is
	///     lost; every other change reports the move first. An overflow is reported before the move as well, and the
	///     watcher stops afterwards, so the move is lost, too.
	/// </summary>
	private NextDelivery TakeAfterHeldMoveOut(Session session, QueuedChange heldMoveOut,
		ChannelReader<QueuedChange> reader, out QueuedChange? queued)
	{
		if (reader.TryPeek(out QueuedChange? next))
		{
			session.HeldMoveOut = null;
			if (IsWatchedDirectoryRemoval(next.Change, next.Location))
			{
				reader.TryRead(out queued);
				return NextDelivery.Change;
			}

			queued = heldMoveOut;
			if (heldMoveOut.MovedOut is { IsDirectChild: true } movedOut)
			{
				next.RemovesWatchOf = movedOut;
			}

			return NextDelivery.Change;
		}

		queued = null;
		if (session.Overflowed)
		{
			session.HeldMoveOut = null;
			return NextDelivery.Overflow;
		}

		return NextDelivery.AwaitAfterMoveOut;
	}

	/// <summary>
	///     Waits up to <see cref="MoveOutPollTimeout" /> for another change after a move out of the watched directory.
	/// </summary>
	/// <returns><see langword="true" />, when another change arrived in time.</returns>
	private static async Task<bool> WaitForChangeAfterMoveOut(ChannelReader<QueuedChange> reader,
		CancellationToken token)
	{
		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
		timeout.CancelAfter(MoveOutPollTimeout);
		try
		{
			return await reader.WaitToReadAsync(timeout.Token).ConfigureAwait(false);
		}
		catch (OperationCanceledException) when (!token.IsCancellationRequested)
		{
			return false;
		}
	}

	private static QueuedChange? ReleaseHeldMoveOut(Session session)
	{
		lock (session.SyncRoot)
		{
			QueuedChange? heldMoveOut = session.HeldMoveOut;
			session.HeldMoveOut = null;
			return heldMoveOut;
		}
	}

	/// <summary>
	///     Windows reports the changes of a read once the handlers of the previous read returned. Changes that happen
	///     while the delivery waits are reported in the current read, which models a watcher that keeps up; the others
	///     wait in the buffer for the next read. When the watched directory is removed, the pending read fails, or,
	///     without a pending read, starting the next read fails, so the buffered changes are lost. An overflow loses
	///     them as well. A session that <see cref="Session.ReadsOnce" /> starts no read after the first one, so it
	///     neither delivers nor fails anymore.
	/// </summary>
	private static NextDelivery TakeNextFromRead(Session session, ChannelReader<QueuedChange> reader,
		out QueuedChange? queued)
	{
		if (session.ReadChanges > 0 && reader.TryRead(out queued))
		{
			session.ReadChanges--;
			session.IsReadPending = false;
			session.HasRead = true;
			return NextDelivery.Change;
		}

		queued = null;
		if (session is { ReadsOnce: true, HasRead: true })
		{
			DiscardBuffer(reader);
			return NextDelivery.None;
		}

		if (session.PendingRemoval != null)
		{
			DiscardBuffer(reader);
			queued = session.PendingRemoval;
			session.PendingRemoval = null;
			session.HasRead = true;
			return NextDelivery.Change;
		}

		if (session.Overflowed)
		{
			DiscardBuffer(reader);
			session.Overflowed = false;
			session.IsReadPending = false;
			session.HasRead = true;
			return NextDelivery.Overflow;
		}

		if (reader.TryRead(out queued))
		{
			session.ReadChanges = reader.Count;
			session.IsReadPending = false;
			session.HasRead = true;
			return NextDelivery.Change;
		}

		session.IsReadPending = true;
		return NextDelivery.None;
	}

	/// <summary>
	///     Before .NET 11, the Linux watcher holds a move out of the watched directory back when another change
	///     follows within <see cref="MoveOutPollTimeout" />, because that change could complete it as a rename, and
	///     reports it only before the next change.
	/// </summary>
	private bool HoldsMoveOutBack(QueuedChange queued)
	{
#if FEATURE_FILESYSTEMWATCHER_LINUX_HOLDS_NO_MOVE_OUT_BACK
		return false;
#else
		return _fileSystem.Execute.IsLinux
		       && queued.Change.ChangeType == WatcherChangeTypes.Renamed
		       && MatchesWatcherPath(queued.Change.OldPath, _includeSubdirectories, queued.Location)
		       && !MatchesWatcherPath(queued.Change.Path, true, queued.Location);
#endif
	}

	/// <summary>
	///     The Linux watcher adds an inotify watch for each subdirectory, which moves with the directory. A directory
	///     moved out of the watched directory therefore stays watched, and its changes are reported under its old
	///     path, until the runtime removes the watch (see <see cref="RemoveWatchOfReportedMoveOut" />).
	/// </summary>
	private bool KeepsWatchOnMovedOutDirectories()
		=> _fileSystem.Execute.IsLinux && _includeSubdirectories;

	/// <summary>
	///     Before .NET 11, the Linux watcher handles a directory that is moved out without reporting it (its
	///     <see cref="NotifyFilter" /> lacks <see cref="NotifyFilters.DirectoryName" />) only after the
	///     <see cref="NotifyFilter" /> check, so it keeps the watch of that directory. The watch also follows further
	///     moves and ends when the directory is deleted, so the mock must see these changes even when it does not
	///     report them:
	///     https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.Linux.cs#L665-L674
	///     <para />
	///     Since .NET 11, the watch ends with the move out before the <see cref="NotifyFilter" /> check.
	/// </summary>
	private bool FollowsUnreportedDirectoryChange(ChangeDescription change)
	{
#if FEATURE_FILESYSTEMWATCHER_LINUX_ENDS_WATCH_OF_MOVED_OUT_DIRECTORY
		return false;
#else
		return KeepsWatchOnMovedOutDirectories()
		       && change is
		       {
			       FileSystemType: FileSystemTypes.Directory,
			       ChangeType: WatcherChangeTypes.Renamed or WatcherChangeTypes.Deleted,
		       };
#endif
	}

	/// <summary>
	///     Keeps watching a directory that the <paramref name="change" /> moves out of the watched directory, see
	///     <see cref="KeepsWatchOnMovedOutDirectories" />.
	/// </summary>
	private MovedOutDirectory? KeepWatchOnMovedOutDirectory(Session session, ChangeDescription change,
		string location)
	{
		if (!KeepsWatchOnMovedOutDirectories()
		    || change.ChangeType != WatcherChangeTypes.Renamed
		    || change.FileSystemType != FileSystemTypes.Directory
		    || change.OldPath == null)
		{
			return null;
		}

		string oldPath = GetNormalizedFullPath(change.OldPath);
		string path = GetNormalizedFullPath(change.Path);
		if (!IsSameOrBelow(oldPath, location) || IsSameOrBelow(path, location))
		{
			return null;
		}

		string relativePath = oldPath[location.Length..]
			.TrimStart(_fileSystem.Execute.Path.DirectorySeparatorChar);

		MovedOutDirectory movedOut = new(
			path, relativePath,
			relativePath.IndexOf(
				_fileSystem.Execute.Path.DirectorySeparatorChar,
				_fileSystem.Execute.StringComparisonMode
			)
			< 0
		);

		lock (session.SyncRoot)
		{
			session.MovedOutDirectories.Add(movedOut);
		}

		return movedOut;
	}

	/// <summary>
	///     Removes the watch of a moved-out directory once the <paramref name="queued" /> change is delivered.
	/// </summary>
	/// <remarks>
	///     Before .NET 11, the runtime removes the watch only when the next change reports the held back move out, and
	///     still reports that change, also when it is a change inside the moved-out directory. It looks the watch up by
	///     comparing the path relative to the watched directory with the names of the subdirectories of the parent, so
	///     it only finds a direct subdirectory of the watched directory. When the move out is reported without a
	///     following change, the watch is not removed at all:
	///     https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.Linux.cs#L624-L652
	///     <para />
	///     Since .NET 11, the watch of every moved-out directory ends when the move is reported, see also
	///     <c>EndWatchOfMovedOutDirectories</c>.
	/// </remarks>
	private static void RemoveWatchOfReportedMoveOut(Session session, QueuedChange queued)
	{
#if FEATURE_FILESYSTEMWATCHER_LINUX_ENDS_WATCH_OF_MOVED_OUT_DIRECTORY
		if (queued.MovedOut is { } movedOut)
		{
			lock (session.SyncRoot)
			{
				session.MovedOutDirectories.Remove(movedOut);
			}
		}
#else
		if (queued.RemovesWatchOf is { } movedOut)
		{
			lock (session.SyncRoot)
			{
				movedOut.IsRemoved = true;
				session.MovedOutDirectories.Remove(movedOut);
			}
		}
#endif
	}

#if FEATURE_FILESYSTEMWATCHER_LINUX_ENDS_WATCH_OF_MOVED_OUT_DIRECTORY
	/// <summary>
	///     Since .NET 11, the next change reports the move out and ends the watch of the moved-out directory, so only
	///     that one change inside the moved-out directory is reported.
	/// </summary>
	private static void EndWatchOfMovedOutDirectories(Session session)
	{
		lock (session.SyncRoot)
		{
			session.MovedOutDirectories.Clear();
		}
	}
#endif

	/// <summary>
	///     Maps a change below a moved-out directory that is still watched to its old path below the watched
	///     <paramref name="location" />, and follows moves and the deletion of the moved-out directories.
	/// </summary>
	private ChangeDescription MapFromMovedOutDirectories(Session session, ChangeDescription change, string location,
		out MovedOutDirectory? reportedBy)
	{
		reportedBy = null;
		if (!KeepsWatchOnMovedOutDirectories())
		{
			return change;
		}

		lock (session.SyncRoot)
		{
			if (session.MovedOutDirectories.Count == 0)
			{
				return change;
			}

			FollowMovedOutDirectories(session, change, location);
			string? path = MapPath(change.Path, out MovedOutDirectory? pathWatch);
			string? oldPath = MapPath(change.OldPath, out MovedOutDirectory? oldPathWatch);
			if (path == null && oldPath == null)
			{
				return change;
			}

			reportedBy = pathWatch ?? oldPathWatch;
			return new ChangeDescription(
				change.ChangeType, change.FileSystemType, change.NotifyFilters,
				_fileSystem.Storage.GetLocation(path ?? change.Path),
				_fileSystem.Storage.GetLocation(oldPath ?? change.OldPath)
			);
		}

		string? MapPath(string? changedPath, out MovedOutDirectory? watch)
		{
			watch = null;
			if (changedPath == null)
			{
				return null;
			}

			string normalized = GetNormalizedFullPath(changedPath);
			foreach (MovedOutDirectory movedOut in session.MovedOutDirectories.Where(movedOut => normalized.Length > movedOut.Location.Length
				&& IsSameOrBelow(normalized, movedOut.Location)))
			{
				watch = movedOut;
				return location + _fileSystem.Execute.Path.DirectorySeparatorChar + movedOut.RelativePath
				       + normalized[movedOut.Location.Length..];
			}

			return null;
		}
	}

	/// <summary>
	///     The inotify watch of a moved-out directory follows further moves and ends when the directory is deleted or
	///     moved back into the watched <paramref name="location" />, where the runtime reuses it for the new path.
	/// </summary>
	private void FollowMovedOutDirectories(Session session, ChangeDescription change, string location)
	{
		if (change.ChangeType == WatcherChangeTypes.Deleted)
		{
			string path = GetNormalizedFullPath(change.Path);
			session.MovedOutDirectories.RemoveAll(movedOut
				=> string.Equals(movedOut.Location, path, _fileSystem.Execute.StringComparisonMode));
		}
		else if (change is { ChangeType: WatcherChangeTypes.Renamed, OldPath: not null })
		{
			string oldPath = GetNormalizedFullPath(change.OldPath);
			string path = GetNormalizedFullPath(change.Path);
			foreach (MovedOutDirectory movedOut in session.MovedOutDirectories.ToList().Where(movedOut => IsSameOrBelow(movedOut.Location, oldPath)))
			{
				movedOut.Location = path + movedOut.Location[oldPath.Length..];
				if (IsSameOrBelow(movedOut.Location, location))
				{
					session.MovedOutDirectories.Remove(movedOut);
				}
			}
		}
	}

	/// <summary>
	///     Raises the overflow, and stops or restarts like the platform.
	/// </summary>
	private void DeliverOverflow(IDisposable changeHandler, CancellationTokenSource cancellationTokenSource)
	{
		bool restarts = false;
		if (StopsDeliveryAfterOverflow())
		{
			restarts = _includeSubdirectories;
			if (!restarts)
			{
				StopSession(changeHandler, cancellationTokenSource);
			}
		}

		NotifyInternalBufferOverflowEvent();
		if (restarts)
		{
			// The Linux watcher restarts to pick up subdirectories it may have missed.
			Restart();
		}
	}

	private static void DiscardBuffer(ChannelReader<QueuedChange> reader)
	{
		while (reader.TryRead(out _))
		{
			// Discard every buffered change
		}
	}

	/// <summary>
	///     Windows reads the changes in batches with <c>ReadDirectoryChangesW</c> and starts the next read only after
	///     the handlers of the current one returned.
	/// </summary>
	private bool ReadsInBatches()
		=> _fileSystem.Execute.IsWindows;

	/// <summary>
	///     Before .NET 11, the Linux watcher delivers the queued changes, reports the overflow and then delivers
	///     nothing more, but keeps <see cref="EnableRaisingEvents" /> set. Only with
	///     <see cref="IncludeSubdirectories" /> it restarts after the overflow.
	/// </summary>
	private bool StopsDeliveryAfterOverflow()
	{
#if FEATURE_FILESYSTEMWATCHER_LINUX_READS_ON_DEDICATED_THREAD
		return false;
#else
		return _fileSystem.Execute.IsLinux;
#endif
	}

	/// <summary>
	///     Creates the buffer between the changes and the delivery, which overflows like the platform while the
	///     handlers are busy: on Windows the buffer of <see cref="InternalBufferSize" />, on Linux before .NET 11 the
	///     inotify queue. Since .NET 11, the Linux watcher reads inotify on its own thread into an unbounded queue, and
	///     macOS raises the handlers in the FSEvents callback, while fseventsd keeps the pending events, so busy
	///     handlers do not cause an overflow there.
	/// </summary>
	private Channel<QueuedChange> CreateBuffer()
	{
		if (ReadsInBatches())
		{
			return Channel.CreateBounded<QueuedChange>((int)_internalBufferSize / BytesPerMessage);
		}

		if (StopsDeliveryAfterOverflow())
		{
			return Channel.CreateBounded<QueuedChange>(InotifyMaxQueuedEvents);
		}

		return Channel.CreateUnbounded<QueuedChange>();
	}

	/// <summary>
	///     Since .NET 11, the macOS watcher reports the removal of the watched directory before the changes that are
	///     still pending, which are lost.
	/// </summary>
	private bool ReportsRemovalBeforeQueuedChanges()
	{
#if FEATURE_FILESYSTEMWATCHER_MAC_REPORTS_REMOVAL_BEFORE_QUEUED_CHANGES
		return _fileSystem.Execute.IsMac;
#else
		return false;
#endif
	}

	private static Task RunDelivery(Func<Task> delivery, CancellationToken token)
	{
#if NETFRAMEWORK
		// The .NET Framework watcher does not flow the ExecutionContext of the caller to the handlers.
		if (!ExecutionContext.IsFlowSuppressed())
		{
			using (ExecutionContext.SuppressFlow())
			{
				return Task.Run(delivery, token);
			}
		}
#endif
		return Task.Run(delivery, token);
	}

	private void StopRaisingEvents()
	{
		_enabled = false;

		if (IsSuspended())
		{
			return;
		}

		lock (_cancellationLock)
		{
			if (_cancellationTokenSource?.IsCancellationRequested == false)
			{
				_cancellationTokenSource.Cancel();
			}
		}

		_changeHandler?.Dispose();
		_changeHandler = null;
	}

	/// <summary>
	///     Windows and Linux keep watching a moved directory, because the handle or inode moves with it. macOS watches
	///     the path, and since .NET 11 the watcher reports the move as an error and stops.
	/// </summary>
	private bool FollowsMovedDirectory()
	{
#if FEATURE_FILESYSTEMWATCHER_REPORTS_MOVED_DIRECTORY
		return _fileSystem.Execute.IsWindows;
#else
		return !_fileSystem.Execute.IsMac;
#endif
	}

	/// <summary>
	///     Since .NET 11, FSEvents on macOS reports a rename of a parent directory like a removal of the watched
	///     directory. Linux follows such a move on every version, because the watched directory gets no event.
	/// </summary>
	private bool ReportsParentMoveAsRemoval()
	{
#if FEATURE_FILESYSTEMWATCHER_MAC_REPORTS_PARENT_MOVE
		return _fileSystem.Execute.IsMac;
#else
		return false;
#endif
	}

	/// <summary>
	///     Moves the watched directory of the <paramref name="session" /> to <paramref name="movedLocation" />. For a
	///     symbolic link, the real watcher holds the target, so the target moved, while changes are still reported
	///     below the link.
	/// </summary>
	private static void FollowWatchedDirectory(Session session, string movedLocation)
	{
		if (session.LinkTarget != null)
		{
			session.LinkTarget = movedLocation;
		}
		else
		{
			session.WatchedLocation = movedLocation;
		}
	}

	/// <summary>
	///     The path in the error when the watched directory is removed on macOS: the runtime watches the real path,
	///     with symbolic links resolved when the watcher starts, and keeps its trailing separator.
	/// </summary>
	private string GetMacWatchedPath(Session session)
		=> (session.LinkTarget ?? session.FullPath) + _fileSystem.Execute.Path.DirectorySeparatorChar;

	/// <summary>
	///     Checks whether the change renames a parent directory of the watched <paramref name="location" />.
	/// </summary>
	private bool TryGetLocationAfterParentMove(ChangeDescription changeDescription, string location,
		[NotNullWhen(true)] out string? movedLocation)
	{
		movedLocation = null;
		if (changeDescription.ChangeType != WatcherChangeTypes.Renamed || changeDescription.OldPath == null)
		{
			return false;
		}

		string oldParent = GetNormalizedFullPath(changeDescription.OldPath);
		if (location.Length <= oldParent.Length + 1
		    || location[oldParent.Length] != _fileSystem.Execute.Path.DirectorySeparatorChar
		    || !location.StartsWith(oldParent, _fileSystem.Execute.StringComparisonMode))
		{
			return false;
		}

		movedLocation = GetNormalizedFullPath(changeDescription.Path) + location[oldParent.Length..];
		return true;
	}

	/// <summary>
	///     The storage moves a directory by first moving each child into the not yet existing destination, but the
	///     operating system only reports the rename of the directory itself.
	/// </summary>
	private bool IsMovedWithAncestor(ChangeDescription changeDescription)
		=> changeDescription.ChangeType == WatcherChangeTypes.Renamed
		   && _fileSystem.Execute.Path.GetDirectoryName(changeDescription.Path) is { Length: > 0 } parent
		   && !_fileSystem.Directory.Exists(parent);

	private bool IsSameOrBelow(string normalizedPath, string location)
		=> normalizedPath.StartsWith(location, _fileSystem.Execute.StringComparisonMode)
		   && (normalizedPath.Length == location.Length
		       || normalizedPath[location.Length] == _fileSystem.Execute.Path.DirectorySeparatorChar);

	private bool IsWatchedDirectory(string? path, string location)
		=> path != null
		   && string.Equals(GetNormalizedFullPath(path), location, _fileSystem.Execute.StringComparisonMode);

	private bool IsWatchedDirectoryRemoval(ChangeDescription changeDescription, string location)
		=> changeDescription.ChangeType switch
		{
			WatcherChangeTypes.Deleted => IsWatchedDirectory(changeDescription.Path, location),
			WatcherChangeTypes.Renamed => IsWatchedDirectory(changeDescription.OldPath, location),
			_ => false,
		};

	/// <summary>
	///     Reacts like the real watcher when the watched directory itself is deleted or renamed.
	/// </summary>
	/// <returns><see langword="true" />, when the watcher stops watching.</returns>
	/// <remarks>
	///     The <paramref name="error" /> must be raised only after the session stopped, so that a restart from the
	///     <see cref="Error" /> handler survives, like in the real watcher.
	/// </remarks>
	private bool StopsOnWatchedDirectoryRemoval(Session session, ChangeDescription item, bool failsPendingRead,
		out Exception? error)
	{
		error = null;
		if (_fileSystem.Execute.IsMac)
		{
#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
			error = CreateWatchedDirectoryDeletedOrMovedException(GetMacWatchedPath(session));
			return true;
#else
			// FSEvents watches the path, so the watcher sees the directory again when it is recreated.
			return false;
#endif
		}

		if (_fileSystem.Execute.IsLinux)
		{
#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
			error = CreateWatchedDirectoryDeletedOrMovedException(session.FullPath);
#endif
			return true;
		}

		// Windows clears the flag when the removal fails the pending read, but keeps it when starting the next read
		// fails; the .NET Framework clears it only after the Error event.
		if (failsPendingRead && !_fileSystem.Execute.IsNetFramework)
		{
			_enabled = false;
		}

		error = ExceptionFactory.AccessDeniedWin32(_fileSystem.Execute);
		return true;
	}

	/// <summary>
	///     Handles an exception from an event handler after the watcher stopped watching: Linux raises it as the
	///     <see cref="Error" /> event, Windows and macOS only write it to the trace output.
	/// </summary>
	/// <remarks>
	///     The real watcher crashes the process on Windows and macOS, and on Linux before .NET 11 when the
	///     <see cref="Error" /> handler throws as well. The mock does not, because that would end the whole test run.
	/// </remarks>
	private void OnHandlerException(Exception exception)
	{
		if (!_fileSystem.Execute.IsLinux)
		{
			TraceIgnoredHandlerException("an event handler", exception);
			return;
		}

		try
		{
			OnError(new ErrorEventArgs(exception));
		}
		catch (Exception errorHandlerException)
		{
			TraceIgnoredHandlerException("the Error handler", errorHandlerException);
		}
	}

	/// <summary>
	///     Reports a swallowed handler exception, so that a test that stops receiving events can see why.
	/// </summary>
	/// <remarks>
	///     <see cref="Debug" /> is compiled out of the released package, but <see cref="Trace" /> is not.
	/// </remarks>
	private void TraceIgnoredHandlerException(string handler, Exception exception)
		=> Trace.WriteLine(
			$"The mocked FileSystemWatcher for '{_directory}' stopped watching, because {handler} threw: {exception}",
			"Testably.Abstractions.Testing");

	/// <summary>
	///     Stops only the session that owns <paramref name="changeHandler" />: the user may already have started a new
	///     one, e.g. from the <see cref="Error" /> handler.
	/// </summary>
	private void StopSession(IDisposable changeHandler, CancellationTokenSource cancellationTokenSource)
	{
		Interlocked.CompareExchange(ref _changeHandler, null, changeHandler);
		changeHandler.Dispose();

		lock (_cancellationLock)
		{
			if (!cancellationTokenSource.IsCancellationRequested)
			{
				cancellationTokenSource.Cancel();
			}
		}
	}

	private static void CheckRenamePremise(RenamedContext context)
	{
		Debug.Assert(
			context is not { ComesFromOutside: true, GoesToInside: true },
			"The premise { ComesFromOutside: true, GoesToInside: true } should have been handled."
		);

		Debug.Assert(
			context is not { ComesFromInside: true, GoesToInside: true },
			"The premise { ComesFromInside: true, GoesToInside: true } should have been handled."
		);

		Debug.Assert(!context.GoesToOutside, "The premise { GoesToOutside: true } should have been handled.");
	}

	/// <summary>
	///     The real watcher never watches anything without a path: on Linux it raises the <see cref="Error" /> event,
	///     on the other platforms it throws.
	/// </summary>
	private void FailToStartWithoutPath()
	{
#if !FEATURE_FILESYSTEMWATCHER_LINUX_THROWS_WITHOUT_PATH
		if (_fileSystem.Execute.IsLinux)
		{
			_enabled = true;
			OnError(new ErrorEventArgs(ExceptionFactory.DirectoryNotFound()));

			return;
		}

#endif
		if (_fileSystem.Execute.IsWindows && !_fileSystem.Execute.IsNetFramework)
		{
			throw ExceptionFactory.ErrorReadingTheDirectory(_directory);
		}

		if (_fileSystem.Execute.IsNetFramework)
		{
			// .NET Framework sets the enabled flag before it fails to start.
			_enabled = true;
		}

		throw ExceptionFactory.PathCannotBeEmpty(_fileSystem.Execute);
	}

	/// <summary>
	///     The real watcher cannot watch a directory that was deleted after the path was set: on Linux it raises the
	///     <see cref="Error" /> event, on the other platforms it throws.
	/// </summary>
	private void FailToStartOnMissingDirectory()
	{
		if (_fileSystem.Execute.IsLinux)
		{
			_enabled = true;
			OnError(new ErrorEventArgs(CreateMissingDirectoryExceptionOnLinux()));

			return;
		}

		if (_fileSystem.Execute.IsMac)
		{
			// macOS resets the flag when it fails to start, also when EndInit starts the watcher.
			_enabled = false;
			throw ExceptionFactory.DirectoryNotFound();
		}

		if (_fileSystem.Execute.IsNetFramework)
		{
			// .NET Framework sets the enabled flag before it fails to start.
			_enabled = true;
		}

		throw ExceptionFactory.ErrorReadingTheDirectory(_directory);
	}

	/// <summary>
	///     Linux reports the failed <c>inotify_add_watch</c> like any missing path: a
	///     <see cref="FileNotFoundException" /> when the parent directory exists, otherwise a
	///     <see cref="DirectoryNotFoundException" />.
	/// </summary>
	private IOException CreateMissingDirectoryExceptionOnLinux()
	{
		char separator = _fileSystem.Execute.Path.DirectorySeparatorChar;
#if FEATURE_FILESYSTEMWATCHER_LINUX_THROWS_WITHOUT_PATH
		// Since .NET 11 the inotify watcher reports the full path instead of the path as it was set.
		string path = TrimEndingSeparator(_fileSystem.Execute.Path.GetFullPath(_directory));
#else
		string path = _directory;
#endif

		string? parent = _fileSystem.Execute.Path.GetDirectoryName(TrimEndingSeparator(path));
		if (!string.IsNullOrEmpty(parent) && _fileSystem.Directory.Exists(parent))
		{
			return ExceptionFactory.FileNotFound(path);
		}

		return ExceptionFactory.DirectoryNotFound(path);

		string TrimEndingSeparator(string value)
		{
			return value.Length > 1 ? value.TrimEnd(separator) : value;
		}
	}

	private void FireCreated(Session session, ChangeDescription item)
	{
		if (!session.IsStopped)
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Created, GetRelativeName(session, item.Path));
		}
	}

	private void FireDeleted(Session session, ChangeDescription item)
	{
		if (!session.IsStopped)
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Deleted, GetRelativeName(session, item.OldPath!));
		}
	}

	private void FireRenamed(Session session, ChangeDescription item)
	{
		if (item.OldPath == null || session.IsStopped)
		{
			return;
		}

		NotifyRenameEventArgs(
			WatcherChangeTypes.Renamed, GetRelativeName(session, item.Path).AsSpan(),
			GetRelativeName(session, item.OldPath).AsSpan()
		);
	}

	private string GetNormalizedFullPath(string path)
	{
		string normalized = _fileSystem.Execute.Path.GetFullPath(path);

		return normalized.TrimEnd(_fileSystem.Execute.Path.DirectorySeparatorChar);
	}

	/// <summary>
	///     Linux and macOS follow symbolic links when they check that the watched directory exists, so they reject a
	///     link that does not end in a directory. Windows only fails when it opens the directory to start watching.
	/// </summary>
	private bool IsWatchableDirectory(string path)
		=> _fileSystem.Directory.Exists(path)
		   && (_fileSystem.Execute.IsWindows || TryResolveLinks(path, out _));

	/// <summary>
	///     Follows the symbolic links of <paramref name="path" /> to the final target.
	/// </summary>
	/// <returns>
	///     <see langword="false" />, when the final target is no existing directory, e.g. because a link points to a
	///     file, to a missing entry or to itself.
	/// </returns>
	private bool TryResolveLinks(string path, [NotNullWhen(true)] out IStorageLocation? target)
	{
		// The number of links Linux follows before it reports a loop (MAXSYMLINKS).
		const int maxLinksToFollow = 40;
		IStorageLocation location = _fileSystem.Storage.GetLocation(path);
		IStorageContainer container = _fileSystem.Storage.GetContainer(location);
		for (int i = 0; container.LinkTarget != null; i++)
		{
			if (i == maxLinksToFollow)
			{
				target = null;
				return false;
			}

			string linkDirectory = location.GetParent()?.FullPath ?? string.Empty;
			location = _fileSystem.Storage.GetLocation(
				_fileSystem.Execute.Path.Combine(linkDirectory, container.LinkTarget));
			container = _fileSystem.Storage.GetContainer(location);
		}

		target = location;
		return container.Type == FileSystemTypes.Directory;
	}

	/// <summary>
	///     The real watcher watches the target of a symbolic link, but reports the paths below the watched link.
	/// </summary>
	private ChangeDescription MapFromLinkTarget(ChangeDescription change, string? linkTarget, string link)
	{
		if (linkTarget == null)
		{
			return change;
		}

		string? path = MapPath(change.Path);
		string? oldPath = MapPath(change.OldPath);
		if (path == null && oldPath == null)
		{
			return change;
		}

		return new ChangeDescription(
			change.ChangeType, change.FileSystemType, change.NotifyFilters,
			_fileSystem.Storage.GetLocation(path ?? change.Path),
			_fileSystem.Storage.GetLocation(oldPath ?? change.OldPath)
		);

		string? MapPath(string? changedPath)
		{
			if (changedPath == null)
			{
				return null;
			}

			string normalized = GetNormalizedFullPath(changedPath);
			return IsSameOrBelow(normalized, linkTarget)
				? link + normalized[linkTarget.Length..]
				: null;
		}
	}

	private string? GetNormalizedParent(string? path)
	{
		if (path == null)
		{
			return null;
		}

		string normalized = GetNormalizedFullPath(path);

		return _fileSystem.Execute.Path.GetDirectoryName(normalized)
			?.TrimEnd(_fileSystem.Execute.Path.DirectorySeparatorChar);
	}

	private string GetRelativeName(Session session, string path)
		=> path[session.FullPath.Length..].TrimStart(_fileSystem.Execute.Path.DirectorySeparatorChar);

	/// <summary>
	///     Counts the number of directory separators inside the relative path to the watched directory.
	/// </summary>
	/// <remarks>Returns -1 if the path is outside the watched directory.</remarks>
	private int GetSubDirectoryCount(Session session, string path)
	{
		string normalizedPath = GetNormalizedFullPath(path);

		if (!IsSameOrBelow(normalizedPath, session.FullPath))
		{
			return -1;
		}

		return normalizedPath[session.FullPath.Length..]
			.TrimStart(_fileSystem.Execute.Path.DirectorySeparatorChar)
			.Count(c => c == _fileSystem.Execute.Path.DirectorySeparatorChar);
	}

	private bool IsInWatchedPath(ChangeDescription changeDescription, string location)
		=> MatchesWatcherPath(changeDescription.Path, _includeSubdirectories, location)
		   || (changeDescription.ChangeType == WatcherChangeTypes.Renamed
		       && MatchesWatcherPath(changeDescription.OldPath, _includeSubdirectories, location));

	private bool IsItemNameChange(ChangeDescription changeDescription)
	{
		string normalizedPath = GetNormalizedFullPath(changeDescription.Path);
		string normalizedOldPath = GetNormalizedFullPath(changeDescription.OldPath!);

		string name = _fileSystem.Execute.Path.GetFileName(normalizedPath);
		string oldName = _fileSystem.Execute.Path.GetFileName(normalizedOldPath);

		if (name.Equals(oldName, _fileSystem.Execute.StringComparisonMode))
		{
			return false;
		}

		if (name.Length == 0 || oldName.Length == 0)
		{
			return false;
		}

		string? parent = _fileSystem.Execute.Path.GetDirectoryName(normalizedPath);
		string? oldParent = _fileSystem.Execute.Path.GetDirectoryName(normalizedOldPath);

		return string.Equals(parent, oldParent, _fileSystem.Execute.StringComparisonMode);
	}

	private bool MatchesWatcherPath(string? path, bool includeSubdirectories, string location)
	{
		if (path == null)
		{
			return false;
		}

		if (includeSubdirectories)
		{
			return IsSameOrBelow(GetNormalizedFullPath(path), location);
		}

		return string.Equals(GetNormalizedParent(path), location, _fileSystem.Execute.StringComparisonMode);
	}

	private void NotifyChange(Session session, ChangeDescription item)
	{
		if (item.ChangeType.HasFlag(WatcherChangeTypes.Created))
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Created, GetRelativeName(session, item.Path));
		}

		if (item.ChangeType.HasFlag(WatcherChangeTypes.Deleted))
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Deleted, GetRelativeName(session, item.Path));
		}

		if (item.ChangeType.HasFlag(WatcherChangeTypes.Changed))
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Changed, GetRelativeName(session, item.Path));
		}

		if (item.ChangeType.HasFlag(WatcherChangeTypes.Renamed))
		{
			TriggerRenameNotification(session, item);
		}

		if (MatchPattern(item.Path) || (item.OldPath != null && MatchPattern(item.OldPath)))
		{
			_fileSystem.ChangeHandler.NotifyWatcherTriggeredChange(item, this);
		}
	}

	private IDisposable RegisterMethod(string name)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathMethod(_directory, name);

	private IDisposable RegisterMethod<T1>(string name, T1 parameter1)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathMethod(_directory, name, parameter1);

	private IDisposable RegisterMethod<T1, T2>(string name, T1 parameter1, T2 parameter2)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathMethod(
			_directory, name, parameter1, parameter2
		);

	private IDisposable RegisterProperty(string name, PropertyAccess access)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathProperty(_directory, name, access);

	private void SetFileSystemEventArgsFullPath(FileSystemEventArgs args)
	{
		if (_fileSystem.SimulationMode == SimulationMode.Native)
		{
			return;
		}

		string fullPath = _fileSystem.Execute.Path.Combine(_directory, args.Name ?? string.Empty);

		// FileSystemEventArgs combines the path with the separator of the host in
		// https://github.com/dotnet/runtime/blob/v8.0.4/src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemEventArgs.cs
		// HACK: To simulate the separator of another OS, the private field must be overwritten using reflection!
		#pragma warning disable S3011 // The private field is the only way to simulate the path separator of another OS.
#if NETFRAMEWORK
		typeof(FileSystemEventArgs)
			.GetField("fullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, fullPath);
#else
		typeof(FileSystemEventArgs)
			.GetField("_fullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, fullPath);
#endif
		#pragma warning restore S3011
	}

	private void SetRenamedEventArgsFullPath(RenamedEventArgs args)
	{
		if (_fileSystem.SimulationMode == SimulationMode.Native)
		{
			return;
		}

		string oldFullPath = _fileSystem.Execute.Path.Combine(_directory, args.OldName ?? string.Empty);

		// See SetFileSystemEventArgsFullPath
		#pragma warning disable S3011 // The private field is the only way to simulate the path separator of another OS.
#if NETFRAMEWORK
		typeof(RenamedEventArgs)
			.GetField("oldFullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, oldFullPath);
#else
		typeof(RenamedEventArgs)
			.GetField("_oldFullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, oldFullPath);
#endif
		#pragma warning restore S3011
	}

	/// <summary>
	///     Raises the appropriate <see cref="Created" />, <see cref="Deleted" />, or <see cref="Renamed" /> events
	///     for a rename operation in the file system. Determines whether an item was moved into, out of,
	///     or within the watched directory, and raises the correct event(s) based on the platform
	///     (Windows, Linux, macOS) and the current watcher settings (such as <see cref="IncludeSubdirectories" />).
	/// </summary>
	private void TriggerRenameNotification(Session session, ChangeDescription item)
	{
		bool comesFromOutside = !MatchesWatcherPath(item.OldPath, true, session.FullPath);
		bool goesToInside = MatchesWatcherPath(item.Path, false, session.FullPath);

		if (comesFromOutside && goesToInside)
		{
			FireCreated(session, item);

			return;
		}

		bool comesFromInside = MatchesWatcherPath(item.OldPath, false, session.FullPath);
		bool goesToOutside = !MatchesWatcherPath(item.Path, true, session.FullPath);

		if (goesToOutside && (comesFromInside || _includeSubdirectories))
		{
			FireDeleted(session, item);

			return;
		}

		if (comesFromInside && goesToInside)
		{
			FireRenamed(session, item);

			return;
		}

		RenamedContext context = new(
			comesFromOutside, comesFromInside, goesToInside, goesToOutside, GetSubDirectoryCount(session, item.OldPath!)
		);

		if (_fileSystem.Execute.IsWindows)
		{
			TriggerWindowsRenameNotification(session, item, context);
		}
		else if (_fileSystem.Execute.IsLinux)
		{
			TriggerLinuxRenameNotification(session, item, context);
		}
		else if (_fileSystem.Execute.IsMac)
		{
			TriggerMacRenameNotification(session, item, context);
		}
		else
		{
			FireRenamed(session, item);
		}
	}

	#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
	private void TriggerWindowsRenameNotification(Session session, ChangeDescription item, RenamedContext context)
	{
		CheckRenamePremise(context);

		if (context.ComesFromOutside)
		{
			if (_includeSubdirectories)
			{
				FireCreated(session, item);
			}
		}
		else if (context.ComesFromInside)
		{
			FireDeleted(session, item);

			if (_includeSubdirectories)
			{
				FireCreated(session, item);
			}
		}
		else if (context.ComesFromNested)
		{
			if (context.GoesToInside)
			{
				if (_includeSubdirectories)
				{
					FireDeleted(session, item);
				}

				FireCreated(session, item);
			}
			else if (IsItemNameChange(item) && _includeSubdirectories)
			{
				FireRenamed(session, item);
			}
			else if (_includeSubdirectories)
			{
				FireDeleted(session, item);
				FireCreated(session, item);
			}
		}
	}

	private void TriggerMacRenameNotification(Session session, ChangeDescription item, RenamedContext context)
	{
		CheckRenamePremise(context);

		if (context.ComesFromInside && item.OldPath != null)
		{
			FireRenamed(session, item);

			return;
		}

		TriggerLinuxRenameNotification(session, item, context);
	}

	private void TriggerLinuxRenameNotification(Session session, ChangeDescription item, RenamedContext context)
	{
		CheckRenamePremise(context);

		bool hasOldPath = item.OldPath != null;

		if (context.ComesFromOutside)
		{
			if (_includeSubdirectories)
			{
				FireCreated(session, item);
			}
		}
		else if (context.ComesFromInside)
		{
			if (_includeSubdirectories && hasOldPath)
			{
				FireRenamed(session, item);
			}
			else
			{
				FireDeleted(session, item);
			}
		}
		else if (context.GoesToInside)
		{
			if (_includeSubdirectories && hasOldPath)
			{
				FireRenamed(session, item);
			}
			else
			{
				FireCreated(session, item);
			}
		}
		else if (_includeSubdirectories && hasOldPath)
		{
			FireRenamed(session, item);
		}
	}
	#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high

	/// <summary>
	///     How a change removes the watched directory.
	/// </summary>
	private enum Removal
	{
		None,

		/// <summary>
		///     The watched directory itself is deleted or renamed.
		/// </summary>
		WatchedDirectory,

		/// <summary>
		///     A parent of the watched directory is renamed, which only macOS since .NET 11 reports as a removal.
		/// </summary>
		ParentMove,
	}

	private sealed class QueuedChange(
		ChangeDescription change,
		string location,
		Removal removal,
		bool failsPendingRead,
		MovedOutDirectory? reportedBy,
		MovedOutDirectory? movedOut)
	{
		public ChangeDescription Change { get; } = change;

		public string Location { get; } = location;

		public Removal Removal { get; } = removal;

		/// <summary>
		///     A read was pending without any change when the change happened, so on Windows a removal of the watched
		///     directory fails it.
		/// </summary>
		public bool FailsPendingRead { get; } = failsPendingRead;

		/// <summary>
		///     The moved-out directory whose watch reports the change, see <see cref="MapFromMovedOutDirectories" />.
		/// </summary>
		public MovedOutDirectory? ReportedBy { get; } = reportedBy;

		/// <summary>
		///     The directory that the change moves out of the watched directory and that stays watched, see
		///     <see cref="KeepWatchOnMovedOutDirectory" />.
		/// </summary>
		public MovedOutDirectory? MovedOut { get; } = movedOut;

		/// <summary>
		///     The change reports a held back move out, so the runtime removes the watch of that moved-out directory
		///     after it, see <see cref="RemoveWatchOfReportedMoveOut" />.
		/// </summary>
		public MovedOutDirectory? RemovesWatchOf { get; set; }
	}

	/// <summary>
	///     A subdirectory that was moved out of the watched directory, but whose inotify watch moved with it.
	/// </summary>
	private sealed class MovedOutDirectory(string location, string relativePath, bool isDirectChild)
	{
		/// <summary>
		///     The current location of the directory.
		/// </summary>
		public string Location { get; set; } = location;

		/// <summary>
		///     The path relative to the watched directory under which the changes are reported.
		/// </summary>
		public string RelativePath { get; } = relativePath;

		/// <summary>
		///     The directory was moved out of the watched directory itself, not out of a subdirectory.
		/// </summary>
		public bool IsDirectChild { get; } = isDirectChild;

		/// <summary>
		///     The runtime removed the watch, so it ignores its pending events.
		/// </summary>
		public bool IsRemoved { get; set; }
	}

	private enum NextDelivery
	{
		None,
		Change,
		Overflow,
		AwaitAfterMoveOut,
	}

	[StructLayout(LayoutKind.Auto)]
	private readonly struct RenamedContext(
		bool comesFromOutside,
		bool comesFromInside,
		bool goesToInside,
		bool goesToOutside,
		int oldSubDirectoryCount
	)
	{
		public bool ComesFromOutside { get; } = comesFromOutside;

		public bool ComesFromInside { get; } = comesFromInside;

		public bool GoesToInside { get; } = goesToInside;

		public bool GoesToOutside { get; } = goesToOutside;

		public bool ComesFromNested { get; } = oldSubDirectoryCount > 0;
	}

	/// <summary>
	///     The state of one watching session, so that a read loop that is still delivering a change after a restart
	///     neither sees the paths of the next session nor raises further events.
	/// </summary>
	private sealed class Session(string fullPath, CancellationToken token)
	{
		/// <summary>
		///     Windows drops the remaining events of a change, e.g. the <c>Created</c> after the <c>Deleted</c> of a
		///     move into a subdirectory, once the watcher was restarted or stopped during its delivery.
		/// </summary>
		public bool IsStopped => token.IsCancellationRequested;

		/// <summary>
		///     The location of the watched directory when the change that the read loop delivers was recorded.
		/// </summary>
		public string FullPath { get; set; } = fullPath;

		/// <summary>
		///     The current location of the watched directory, as the change callback sees it. Each queued change carries
		///     the location it was recorded under, because the moves that change it are not queued.
		/// </summary>
		public string WatchedLocation { get; set; } = fullPath;

		/// <summary>
		///     The current location of the target, when the watched directory is a symbolic link. The real watcher
		///     holds the target, so only moves of the target or its parents affect it, while the changes are reported
		///     below the link at <see cref="WatchedLocation" />.
		/// </summary>
		public string? LinkTarget { get; set; }

		/// <summary>
		///     Guards the state below and the buffer, so that concurrent changes see the state in the order of the
		///     buffer.
		/// </summary>
#if NET9_0_OR_GREATER
		public Lock SyncRoot { get; } = new();
#else
		public object SyncRoot { get; } = new();
#endif

		/// <summary>
		///     The delivery waits for changes, so the next change completes the pending read.
		/// </summary>
		public bool IsReadPending { get; set; } = true;

		/// <summary>
		///     The number of queued changes that belong to a completed read and are delivered in any case.
		/// </summary>
		public int ReadChanges { get; set; }

		/// <summary>
		///     The session starts no read after the first one, see <see cref="_readsOnce" />.
		/// </summary>
		public bool ReadsOnce { get; set; }

		/// <summary>
		///     The first read completed.
		/// </summary>
		public bool HasRead { get; set; }

		/// <summary>
		///     The buffer overflowed and the overflow was not delivered yet. Until then, the platform loses every
		///     further change.
		/// </summary>
		public bool Overflowed { get; set; }

		/// <summary>
		///     A removal of the watched directory that is delivered outside the order of the buffer.
		/// </summary>
		public QueuedChange? PendingRemoval { get; set; }

		/// <summary>
		///     A move out of the watched directory that waits for the next change, see <see cref="HoldsMoveOutBack" />.
		/// </summary>
		public QueuedChange? HeldMoveOut { get; set; }

		/// <summary>
		///     The moved-out directories that are still watched, see <see cref="KeepWatchOnMovedOutDirectory" />.
		/// </summary>
		public List<MovedOutDirectory> MovedOutDirectories { get; } = [];
	}
}
