// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from System.IO.FileSystemWatcher in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.cs)
// to watch the MockFileSystem instead of the real file system.

using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Mocked instance of a <see cref="IFileSystemWatcher" /> that behaves like the watcher on macOS.
/// </summary>
internal class MacFileSystemWatcherMock : FileSystemWatcherMockBase
{
	public MacFileSystemWatcherMock(MockFileSystem fileSystem) : base(fileSystem)
	{
	}

	public MacFileSystemWatcherMock(MockFileSystem fileSystem, string path) : base(fileSystem, path)
	{
	}

	public MacFileSystemWatcherMock(MockFileSystem fileSystem, string path, string filter)
		: base(fileSystem, path, filter)
	{
	}

	/// <inheritdoc cref="IFileSystemWatcher.WaitForChanged(WatcherChangeTypes, int)" />
	public override IWaitForChangedResult WaitForChanged(WatcherChangeTypes changeType, int timeout)
	{
		using IDisposable registration = RegisterMethod(nameof(WaitForChanged), changeType, timeout);

		// The full framework implementation doesn't do any argument validation, so
		// none is done here, either.

		TaskCompletionSource<IWaitForChangedResult> tcs = new();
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
		// macOS raises the handlers in the FSEvents callback, while fseventsd keeps the pending events, so busy
		// handlers do not cause an overflow.
		Channel<QueuedChange> channel = Channel.CreateUnbounded<QueuedChange>();
		CancellationToken token = cancellationTokenSource.Token;
		string fullPath = GetNormalizedFullPath(_directory);
		string targetPath = GetNormalizedFullPath(watchedTarget.FullPath);
		MacSession session = new(fullPath, token)
		{
			LinkTarget = string.Equals(fullPath, targetPath, _fileSystem.Execute.StringComparisonMode)
				? null
				: targetPath,
		};

		IDisposable changeHandler = _fileSystem.Notify.OnEvent(
			change => HandleChange(session, channel.Writer, fullPath, change),
			change => (_notifyFilters & change.NotifyFilters) != 0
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
	private void HandleChange(MacSession session, ChannelWriter<QueuedChange> writer, string fullPath,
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
		Removal removal;
		if (IsWatchedDirectoryRemoval(c, location))
		{
			removal = Removal.WatchedDirectory;
		}
		else if (TryGetLocationAfterParentMove(c, session.LinkTarget ?? location, out _))
		{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
			// Since .NET 11, FSEvents reports a rename of a parent directory like a removal of the watched
			// directory.
			removal = Removal.ParentMove;
#else
			return;
#endif
		}
		// No platform reports a change of the watched directory itself, not even its recreation.
		else if (!IsWatchedDirectory(c.Path, location) && IsInWatchedPath(c, location))
		{
			if ((_notifyFilters & change.NotifyFilters) == 0)
			{
				return;
			}

			removal = Removal.None;
		}
		else
		{
			return;
		}

		Enqueue(session, writer, c, location, removal);
	}

	/// <summary>
	///     Delivers the buffered changes of the <paramref name="session" /> until it stops.
	/// </summary>
	private async Task DeliverChanges(MacSession session, Channel<QueuedChange> channel,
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

					if (next == NextDelivery.Overflow)
					{
						NotifyInternalBufferOverflowEvent();
					}
					else if (queued != null)
					{
						Deliver(session, queued, changeHandler, cancellationTokenSource);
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
			// The real watcher crashes the process, which would end the whole test run.
			TraceIgnoredHandlerException("an event handler", exception);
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
	private void Deliver(MacSession session, QueuedChange queued, IDisposable changeHandler,
		CancellationTokenSource cancellationTokenSource)
	{
		ChangeDescription c = queued.Change;
		session.FullPath = queued.Location;
		if (IsWatchedDirectoryRemoval(c, session.FullPath))
		{
			if (!StopsOnWatchedDirectoryRemoval(session, out Exception? error))
			{
				return;
			}

			StopSession(changeHandler, cancellationTokenSource);
			if (error != null)
			{
				OnError(new ErrorEventArgs(error));
			}
		}
		else if (queued.Removal == Removal.ParentMove)
		{
			StopSession(changeHandler, cancellationTokenSource);
			OnError(new ErrorEventArgs(ExceptionFactory.WatchedDirectoryDeletedOrMoved(GetMacWatchedPath(session))));
		}
		else
		{
			NotifyChange(session, c);
		}
	}

	/// <summary>
	///     Writes the <paramref name="changeDescription" /> into the buffer, unless the platform loses it.
	/// </summary>
	private static void Enqueue(MacSession session, ChannelWriter<QueuedChange> writer,
		ChangeDescription changeDescription, string location, Removal removal)
	{
		lock (session.SyncRoot)
		{
			if (session.PendingRemoval != null)
			{
				return;
			}

			QueuedChange change = new(changeDescription, location, removal);
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
			// Since .NET 11, the watcher reports the removal of the watched directory before the changes that are
			// still pending, which are lost.
			if (removal != Removal.None)
			{
				session.PendingRemoval = change;
				// Wakes up a delivery that waits for changes; a full buffer means that the delivery is busy anyway.
				writer.TryWrite(change);
				return;
			}
#endif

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
	private static NextDelivery TakeNext(MacSession session, ChannelReader<QueuedChange> reader,
		out QueuedChange? queued)
	{
		lock (session.SyncRoot)
		{
			queued = null;
			if (session.PendingRemoval != null)
			{
				queued = session.PendingRemoval;
				session.PendingRemoval = null;
				return NextDelivery.Change;
			}

			if (session.Overflowed && reader.Count == 0)
			{
				return NextDelivery.Overflow;
			}

			if (!reader.TryRead(out queued))
			{
				return NextDelivery.None;
			}

			return NextDelivery.Change;
		}
	}

	/// <summary>
	///     The path in the error when the watched directory is removed on macOS: the runtime watches the real path,
	///     with symbolic links resolved when the watcher starts, and keeps its trailing separator.
	/// </summary>
	private string GetMacWatchedPath(MacSession session)
		=> (session.LinkTarget ?? session.FullPath) + _fileSystem.Execute.Path.DirectorySeparatorChar;

	/// <summary>
	///     Reacts like the real watcher when the watched directory itself is deleted or renamed.
	/// </summary>
	/// <returns><see langword="true" />, when the watcher stops watching.</returns>
	/// <remarks>
	///     The <paramref name="error" /> must be raised only after the session stopped, so that a restart from the
	///     <see cref="FileSystemWatcherMockBase.Error" /> handler survives, like in the real watcher.
	/// </remarks>
	private bool StopsOnWatchedDirectoryRemoval(MacSession session, out Exception? error)
	{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
		error = ExceptionFactory.WatchedDirectoryDeletedOrMoved(GetMacWatchedPath(session));
		return true;
#else
		error = null;
		// FSEvents watches the path, so the watcher sees the directory again when it is recreated.
		return false;
#endif
	}

	/// <summary>
	///     The real watcher never watches anything without a path: on macOS it throws.
	/// </summary>
	protected override void FailToStartWithoutPath()
		=> throw ExceptionFactory.PathCannotBeEmpty(_fileSystem.Execute);

	/// <summary>
	///     The real watcher cannot watch a directory that was deleted after the path was set: on macOS it throws.
	/// </summary>
	protected override void FailToStartOnMissingDirectory()
	{
		// macOS resets the flag when it fails to start, also when EndInit starts the watcher.
		_enabled = false;
		throw ExceptionFactory.DirectoryNotFound();
	}

	/// <summary>
	///     macOS follows symbolic links when it checks that the watched directory exists, so it rejects a link that
	///     does not end in a directory.
	/// </summary>
	protected override bool IsWatchableDirectory(string path)
		=> _fileSystem.Directory.Exists(path)
		   && TryResolveLinks(path, out _);

	protected override void TriggerRenameNotificationCore(Session session, ChangeDescription item,
		RenamedContext context)
	{
		CheckRenamePremise(context);

		if (context.ComesFromInside || _includeSubdirectories)
		{
			FireRenamed(session, item);
		}
		else if (context.GoesToInside)
		{
			FireCreated(session, item);
		}
	}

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
		///     A parent of the watched directory is renamed, which macOS reports as a removal since .NET 11.
		/// </summary>
		ParentMove,
	}

	private sealed class QueuedChange(
		ChangeDescription change,
		string location,
		Removal removal)
	{
		public ChangeDescription Change { get; } = change;

		public string Location { get; } = location;

		public Removal Removal { get; } = removal;
	}

	private sealed class MacSession(string fullPath, CancellationToken token) : Session(fullPath, token)
	{
		/// <summary>
		///     A removal of the watched directory that is delivered outside the order of the buffer.
		/// </summary>
		public QueuedChange? PendingRemoval { get; set; }
	}
}
