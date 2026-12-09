// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from System.IO.FileSystemWatcher in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.cs)
// to watch the MockFileSystem instead of the real file system.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Mocked instance of a <see cref="IFileSystemWatcher" /> that behaves like the watcher on Linux.
/// </summary>
internal class LinuxFileSystemWatcherMock : FileSystemWatcherMockBase
{
	/// <summary>
	///     The default limit of the inotify queue (<c>/proc/sys/fs/inotify/max_queued_events</c>, see inotify(7)),
	///     which overflows before .NET 11 instead of a buffer of
	///     <see cref="FileSystemWatcherMockBase.InternalBufferSize" />.
	/// </summary>
	private const int INotifyMaxQueuedEvents = 16384;

	/// <summary>
	///     How long the watcher before .NET 11 waits for another change before it reports a move out of the
	///     watched directory, see <see cref="HoldsMoveOutBack" />.
	/// </summary>
	/// <remarks>
	///     The runtime polls inotify for 2 ms, because "community research showed that a few milliseconds was enough
	///     to allow the vast majority of MOVED_TO events that were going to show up to actually arrive":
	///     https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.Linux.cs#L700-L733
	/// </remarks>
	private static readonly TimeSpan MoveOutPollTimeout = TimeSpan.FromMilliseconds(2);

	public LinuxFileSystemWatcherMock(MockFileSystem fileSystem) : base(fileSystem)
	{
	}

	public LinuxFileSystemWatcherMock(MockFileSystem fileSystem, string path) : base(fileSystem, path)
	{
	}

	public LinuxFileSystemWatcherMock(MockFileSystem fileSystem, string path, string filter)
		: base(fileSystem, path, filter)
	{
	}

	/// <inheritdoc cref="IFileSystemWatcher.WaitForChanged(WatcherChangeTypes, int)" />
	public override IWaitForChangedResult WaitForChanged(WatcherChangeTypes changeType, int timeout)
	{
		using IDisposable registration = RegisterMethod(nameof(WaitForChanged), changeType, timeout);

		// The full framework implementation doesn't do any argument validation, so
		// none is done here, either.

		TaskCompletionSource<IWaitForChangedResult>? tcs = new();
		FileSystemEventHandler? fseh = null;
		RenamedEventHandler? reh = null;

		// Register the event handlers based on what events are desired.  The full framework
		// doesn't register for the Error event, so this doesn't either.
		if ((changeType
		     & (WatcherChangeTypes.Created
		        | WatcherChangeTypes.Deleted
		        | WatcherChangeTypes.Changed))
		    != 0)
		{
			fseh = (_, e) =>
			{
				if ((e.ChangeType & changeType) != 0)
				{
					tcs.TrySetResult(
						new WaitForChangedResultMock(
							e.ChangeType, e.Name, oldName: null, timedOut: false
						)
					);
				}
			};

			if (changeType.HasFlag(WatcherChangeTypes.Created))
			{
				Created += fseh;
			}

			if (changeType.HasFlag(WatcherChangeTypes.Deleted))
			{
				Deleted += fseh;
			}

			if (changeType.HasFlag(WatcherChangeTypes.Changed))
			{
				Changed += fseh;
			}
		}

		if (changeType.HasFlag(WatcherChangeTypes.Renamed))
		{
			reh = (_, e) =>
			{
				if ((e.ChangeType & changeType) != 0)
				{
					tcs.TrySetResult(
						new WaitForChangedResultMock(e.ChangeType, e.Name, e.OldName, timedOut: false)
					);
				}
			};

			Renamed += reh;
		}

		try
		{
			// Enable the FSW if it wasn't already.
			bool wasEnabled = EnableRaisingEvents;

			if (!wasEnabled)
			{
				EnableRaisingEvents = true;
			}

			// Block until an appropriate event arrives or until we timeout.
			Debug.Assert(EnableRaisingEvents, "Expected EnableRaisingEvents to be true");
			tcs.Task.Wait(timeout);

			// Reset the enabled state to what it was.
			EnableRaisingEvents = wasEnabled;
		}
		finally
		{
			// Unregister the event handlers.
			if (reh != null)
			{
				Renamed -= reh;
			}

			if (fseh != null)
			{
				if (changeType.HasFlag(WatcherChangeTypes.Changed))
				{
					Changed -= fseh;
				}

				if (changeType.HasFlag(WatcherChangeTypes.Deleted))
				{
					Deleted -= fseh;
				}

				if (changeType.HasFlag(WatcherChangeTypes.Created))
				{
					Created -= fseh;
				}
			}
		}

		// Return the results.
		return tcs.Task.Status == TaskStatus.RanToCompletion
			? tcs.Task.Result
			: WaitForChangedResultMock.TimedOutResult;
	}

	protected override void StartRaisingEventsCore(IStorageLocation watchedTarget,
		CancellationTokenSource cancellationTokenSource)
	{
		Channel<QueuedChange> channel = CreateBuffer();
		CancellationToken token = cancellationTokenSource.Token;
		string fullPath = GetNormalizedFullPath(_directory);
		string targetPath = GetNormalizedFullPath(watchedTarget.FullPath);
		LinuxSession session = new(fullPath, token)
		{
			LinkTarget = string.Equals(fullPath, targetPath, _fileSystem.Execute.StringComparisonMode)
				? null
				: targetPath,
		};

		IDisposable changeHandler = _fileSystem.Notify.OnEvent(
			change => HandleChange(session, channel.Writer, fullPath, change),
			change => (_notifyFilters & change.NotifyFilters) != 0
			          || FollowsUnreportedDirectoryChange(change)
			          || IsWatchedDirectoryRemoval(
				          MapFromLinkTarget(change, session.LinkTarget, fullPath), session.WatchedLocation)
			          || TryGetLocationAfterParentMove(change, session.LinkTarget ?? session.WatchedLocation, out _)
		);
		_changeHandler = changeHandler;

		_enabled = true;

		_ = Task.Run(
			() => DeliverChanges(session, channel, changeHandler, cancellationTokenSource), CancellationToken.None);
	}

	/// <summary>
	///     Records a <paramref name="change" /> of the file system in the buffer of the <paramref name="session" />,
	///     unless the platform does not report it. The <paramref name="fullPath" /> is the watched directory when the
	///     session started, also for a watched link.
	/// </summary>
	private void HandleChange(LinuxSession session, ChannelWriter<QueuedChange> writer, string fullPath,
		ChangeDescription change)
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
		if (IsWatchedDirectoryRemoval(c, location))
		{
#if !FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
			if (c.ChangeType == WatcherChangeTypes.Renamed)
			{
				// The inode moves with the directory and the platform raises no event for the move, so it
				// must not take a place in the buffer.
				FollowWatchedDirectory(session, GetNormalizedFullPath(c.Path));
				return;
			}
#endif
		}
		else if (TryGetLocationAfterParentMove(c, session.LinkTarget ?? location, out string? movedLocation))
		{
			// The watched directory gets no event when a parent is moved, so the watch follows it.
			FollowWatchedDirectory(session, movedLocation);
			return;
		}
		// No platform reports a change of the watched directory itself, not even its recreation.
		else if (!IsWatchedDirectory(c.Path, location) && IsInWatchedPath(c, location))
		{
			if ((_notifyFilters & change.NotifyFilters) == 0)
			{
#if !FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
				KeepWatchOnMovedOutDirectory(session, c, location);
#endif
				return;
			}

#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
			EndWatchOfMovedOutDirectories(session);
#endif
			movedOut = KeepWatchOnMovedOutDirectory(session, c, location);
		}
		else
		{
			return;
		}

		Enqueue(session, writer, c, location, reportedBy, movedOut);
	}

	/// <summary>
	///     Delivers the buffered changes of the <paramref name="session" /> until it stops.
	/// </summary>
	private async Task DeliverChanges(LinuxSession session, Channel<QueuedChange> channel,
		IDisposable changeHandler, CancellationTokenSource cancellationTokenSource)
	{
		CancellationToken token = cancellationTokenSource.Token;
		ChannelReader<QueuedChange> reader = channel.Reader;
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
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
						NotifyInternalBufferOverflowEvent();
#else
						// Before .NET 11, the watcher delivers nothing more after the overflow, but keeps
						// EnableRaisingEvents set. Only with IncludeSubdirectories it restarts, to pick up
						// subdirectories it may have missed.
						bool restarts = _includeSubdirectories;
						if (!restarts)
						{
							StopSession(changeHandler, cancellationTokenSource);
						}

						NotifyInternalBufferOverflowEvent();
						if (restarts)
						{
							Restart();
						}
#endif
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
	}

	/// <summary>
	///     Delivers a queued change of the <paramref name="session" />, or stops the session when the change removes
	///     the watched directory.
	/// </summary>
	private void Deliver(LinuxSession session, QueuedChange queued, IDisposable changeHandler,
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
			StopSession(changeHandler, cancellationTokenSource);
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
			OnError(new ErrorEventArgs(ExceptionFactory.WatchedDirectoryDeletedOrMoved(session.FullPath)));
#endif
		}
		else
		{
			NotifyChange(session, c);
		}
	}

	/// <summary>
	///     Writes the <paramref name="changeDescription" /> into the buffer, unless the platform loses it.
	/// </summary>
	private static void Enqueue(LinuxSession session, ChannelWriter<QueuedChange> writer,
		ChangeDescription changeDescription, string location, MovedOutDirectory? reportedBy,
		MovedOutDirectory? movedOut)
	{
		lock (session.SyncRoot)
		{
			QueuedChange change = new(changeDescription, location, reportedBy, movedOut);
			if (session.Overflowed)
			{
				return;
			}

			if (!writer.TryWrite(change))
			{
				session.Overflowed = true;
			}
		}
	}

	/// <summary>
	///     Takes what the delivery reports next: a queued change, a removal of the watched directory or an overflow.
	/// </summary>
	private NextDelivery TakeNext(LinuxSession session, ChannelReader<QueuedChange> reader, out QueuedChange? queued)
	{
		lock (session.SyncRoot)
		{
			queued = null;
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
	private NextDelivery TakeAfterHeldMoveOut(LinuxSession session, QueuedChange heldMoveOut,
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

	private static QueuedChange? ReleaseHeldMoveOut(LinuxSession session)
	{
		lock (session.SyncRoot)
		{
			QueuedChange? heldMoveOut = session.HeldMoveOut;
			session.HeldMoveOut = null;
			return heldMoveOut;
		}
	}

	/// <summary>
	///     Before .NET 11, the watcher holds a move out of the watched directory back when another change follows
	///     within <see cref="MoveOutPollTimeout" />, because that change could complete it as a rename, and reports it
	///     only before the next change.
	/// </summary>
	private bool HoldsMoveOutBack(QueuedChange queued)
	{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
		return false;
#else
		return queued.Change.ChangeType == WatcherChangeTypes.Renamed
		       && MatchesWatcherPath(queued.Change.OldPath, _includeSubdirectories, queued.Location)
		       && !MatchesWatcherPath(queued.Change.Path, true, queued.Location);
#endif
	}

	/// <summary>
	///     The watcher adds an inotify watch for each subdirectory, which moves with the directory. A directory moved
	///     out of the watched directory therefore stays watched, and its changes are reported under its old path,
	///     until the runtime removes the watch (see <see cref="RemoveWatchOfReportedMoveOut" />).
	/// </summary>
	private bool KeepsWatchOnMovedOutDirectories()
		=> _includeSubdirectories;

	/// <summary>
	///     Before .NET 11, the watcher handles a directory that is moved out without reporting it (its
	///     <see cref="FileSystemWatcherMockBase.NotifyFilter" /> lacks <see cref="NotifyFilters.DirectoryName" />)
	///     only after the <see cref="FileSystemWatcherMockBase.NotifyFilter" /> check, so it keeps the watch of that
	///     directory. The watch also follows further moves and ends when the directory is deleted, so the mock must see
	///     these changes even when it does not report them:
	///     https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.Linux.cs#L665-L674
	///     <para />
	///     Since .NET 11, the watch ends with the move out before the
	///     <see cref="FileSystemWatcherMockBase.NotifyFilter" /> check.
	/// </summary>
	private bool FollowsUnreportedDirectoryChange(ChangeDescription change)
	{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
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
	private MovedOutDirectory? KeepWatchOnMovedOutDirectory(LinuxSession session, ChangeDescription change,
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
	private static void RemoveWatchOfReportedMoveOut(LinuxSession session, QueuedChange queued)
	{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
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

#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
	/// <summary>
	///     Since .NET 11, the next change reports the move out and ends the watch of the moved-out directory, so only
	///     that one change inside the moved-out directory is reported.
	/// </summary>
	private static void EndWatchOfMovedOutDirectories(LinuxSession session)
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
	private ChangeDescription MapFromMovedOutDirectories(LinuxSession session, ChangeDescription change, string location,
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
	private void FollowMovedOutDirectories(LinuxSession session, ChangeDescription change, string location)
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
	///     Creates the buffer between the changes and the delivery, which overflows like the inotify queue before
	///     .NET 11 while the handlers are busy. Since .NET 11, the watcher reads inotify on its own thread into an
	///     unbounded queue, so busy handlers do not cause an overflow.
	/// </summary>
	private static Channel<QueuedChange> CreateBuffer()
	{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
		return Channel.CreateUnbounded<QueuedChange>();
#else
		return Channel.CreateBounded<QueuedChange>(INotifyMaxQueuedEvents);
#endif
	}

	/// <summary>
	///     Handles an exception from an event handler after the watcher stopped watching: Linux raises it as the
	///     <see cref="FileSystemWatcherMockBase.Error" /> event.
	/// </summary>
	/// <remarks>
	///     The real watcher before .NET 11 crashes the process when the
	///     <see cref="FileSystemWatcherMockBase.Error" /> handler throws as well. The mock does not, because that would
	///     end the whole test run.
	/// </remarks>
	private void OnHandlerException(Exception exception)
	{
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
	///     The real watcher never watches anything without a path: before .NET 11 Linux raises the
	///     <see cref="FileSystemWatcherMockBase.Error" /> event, since .NET 11 it throws.
	/// </summary>
	protected override void FailToStartWithoutPath()
	{
#if FEATURE_FILESYSTEMWATCHER_LINUX_THROWS_WITHOUT_PATH
		throw ExceptionFactory.PathCannotBeEmpty(_fileSystem.Execute);
#else
		_enabled = true;
		OnError(new ErrorEventArgs(ExceptionFactory.DirectoryNotFound()));
#endif
	}

	/// <summary>
	///     The real watcher cannot watch a directory that was deleted after the path was set: Linux raises the
	///     <see cref="FileSystemWatcherMockBase.Error" /> event.
	/// </summary>
	protected override void FailToStartOnMissingDirectory()
	{
		_enabled = true;
		OnError(new ErrorEventArgs(CreateMissingDirectoryExceptionOnLinux()));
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

	/// <summary>
	///     Linux follows symbolic links when it checks that the watched directory exists, so it rejects a link that
	///     does not end in a directory.
	/// </summary>
	protected override bool IsWatchableDirectory(string path)
		=> _fileSystem.Directory.Exists(path)
		   && TryResolveLinks(path, out _);

	protected override void TriggerRenameNotificationCore(Session session, ChangeDescription item,
		RenamedContext context)
	{
		CheckRenamePremise(context);

		if (_includeSubdirectories)
		{
			FireRenamed(session, item);
		}
		else if (context.ComesFromInside)
		{
			FireDeleted(session, item);
		}
		else if (context.GoesToInside)
		{
			FireCreated(session, item);
		}
	}

	private sealed class QueuedChange(
		ChangeDescription change,
		string location,
		MovedOutDirectory? reportedBy,
		MovedOutDirectory? movedOut)
	{
		public ChangeDescription Change { get; } = change;

		public string Location { get; } = location;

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

	private sealed class LinuxSession(string fullPath, CancellationToken token) : Session(fullPath, token)
	{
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
