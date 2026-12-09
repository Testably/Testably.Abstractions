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
///     Mocked instance of a <see cref="IFileSystemWatcher" /> that behaves like the watcher on Windows.
/// </summary>
internal class WindowsFileSystemWatcherMock : FileSystemWatcherMockBase
{
	/// <summary>
	///     Simulated bytes per message to calculate the size of the channel relative to the
	///     <see cref="FileSystemWatcherMockBase.InternalBufferSize" />.
	/// </summary>
	private const int BytesPerMessage = 128;

	/// <summary>
	///     The milliseconds that the deletion of the watched directory waits for running handlers to keep up.
	/// </summary>
	/// <remarks>
	///     The real watcher delivers the changes of a recursive deletion before the watched directory itself is
	///     removed, unless a handler is busy. The mock removes the content within microseconds, so without the wait
	///     its delivery would mostly fall behind.
	/// </remarks>
	private const int KeepUpTimeout = 100;

	/// <summary>
	///     The milliseconds that the deletion of the watched directory waits for a starved thread pool to start the
	///     delivery, before it assumes that the handlers keep up.
	/// </summary>
	private const int DeliveryStartTimeout = 1000;

	/// <summary>
	///     The .NET Framework starts only one read when <see cref="WaitForChanged(WatcherChangeTypes, int)" /> enables
	///     a disabled watcher (<c>runOnce</c>), so it misses every change after the first read.
	/// </summary>
	private bool _readsOnce;

	public WindowsFileSystemWatcherMock(MockFileSystem fileSystem) : base(fileSystem)
	{
	}

	public WindowsFileSystemWatcherMock(MockFileSystem fileSystem, string path) : base(fileSystem, path)
	{
	}

	public WindowsFileSystemWatcherMock(MockFileSystem fileSystem, string path, string filter)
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
				_readsOnce = _fileSystem.Execute.IsNetFramework;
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
			_readsOnce = false;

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
		Channel<QueuedChange> channel =
			Channel.CreateBounded<QueuedChange>((int)_internalBufferSize / BytesPerMessage);
		CancellationToken token = cancellationTokenSource.Token;
		string fullPath = GetNormalizedFullPath(_directory);
		string targetPath = GetNormalizedFullPath(watchedTarget.FullPath);
		WindowsSession session = new(fullPath, token)
		{
			ReadsOnce = _readsOnce,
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

		_ = RunDelivery(
			() => DeliverChanges(session, channel, changeHandler, cancellationTokenSource));
	}

	/// <summary>
	///     Records a <paramref name="change" /> of the file system in the buffer of the <paramref name="session" />,
	///     unless the platform does not report it. The <paramref name="fullPath" /> is the watched directory when the
	///     session started, also for a watched link.
	/// </summary>
	private void HandleChange(WindowsSession session, ChannelWriter<QueuedChange> writer, string fullPath,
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
		bool isDeliveryLate = false;
		if (IsWatchedDirectoryRemoval(c, location))
		{
			if (c.ChangeType == WatcherChangeTypes.Renamed)
			{
				// The handle moves with the directory and the platform raises no event for the move, so it
				// must not take a place in the buffer.
				FollowWatchedDirectory(session, GetNormalizedFullPath(c.Path));
				return;
			}

			removal = Removal.WatchedDirectory;
			isDeliveryLate = !WaitForTheHandlers(session);
		}
		else if (TryGetLocationAfterParentMove(c, session.LinkTarget ?? location, out _))
		{
			return;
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

		Enqueue(session, writer, c, location, removal, isDeliveryLate);
	}

	/// <summary>
	///     Delivers the buffered changes of the <paramref name="session" /> until it stops.
	/// </summary>
	private async Task DeliverChanges(WindowsSession session, Channel<QueuedChange> channel,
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
	private void Deliver(WindowsSession session, QueuedChange queued, IDisposable changeHandler,
		CancellationTokenSource cancellationTokenSource)
	{
		ChangeDescription c = queued.Change;
		session.FullPath = queued.Location;
		if (IsWatchedDirectoryRemoval(c, session.FullPath))
		{
			if (!StopsOnWatchedDirectoryRemoval(queued.FailsPendingRead, out Exception? error))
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
		else
		{
			NotifyChange(session, c);
		}
	}

	/// <summary>
	///     Writes the <paramref name="changeDescription" /> into the buffer, unless the platform loses it. When the
	///     delivery did not even start in time, nothing tells that the handlers fall behind, so a removal fails the
	///     pending read.
	/// </summary>
	private static void Enqueue(WindowsSession session, ChannelWriter<QueuedChange> writer,
		ChangeDescription changeDescription, string location, Removal removal, bool isDeliveryLate)
	{
		lock (session.SyncRoot)
		{
			if (session.PendingRemoval != null)
			{
				return;
			}

			// The first change completes the pending read, so a removal after it only fails starting the next read.
			QueuedChange change = new(changeDescription, location, removal,
				session.IsWaitingForChanges || isDeliveryLate);
			if (removal != Removal.None)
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
	/// <remarks>
	///     Windows reports the changes of a read once the handlers of the previous read returned. Changes that happen
	///     while the delivery waits are reported in the current read, which models a watcher that keeps up; the others
	///     wait in the buffer for the next read. When the watched directory is removed, the pending read fails, or,
	///     without a pending read, starting the next read fails, so the buffered changes are lost. An overflow loses
	///     them as well. A session that <see cref="WindowsSession.ReadsOnce" /> starts no read after the first one, so it
	///     neither delivers nor fails anymore.
	/// </remarks>
	private static NextDelivery TakeNext(WindowsSession session, ChannelReader<QueuedChange> reader,
		out QueuedChange? queued)
	{
		lock (session.SyncRoot)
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
	}

	/// <summary>
	///     Waits until the delivery reported the queued changes, but only up to <see cref="KeepUpTimeout" /> once it
	///     runs the handlers, so that a busy thread pool does not look like a busy handler.
	/// </summary>
	/// <returns>
	///     <see langword="false" />, when the delivery did not start within <see cref="DeliveryStartTimeout" />.
	/// </returns>
	private static bool WaitForTheHandlers(WindowsSession session)
	{
		if (!SpinWait.SpinUntil(
			    () => IsInState(session, s => !s.IsReadPending || s.ReadChanges == 0 || s.IsStopped),
			    DeliveryStartTimeout))
		{
			return false;
		}

		_ = SpinWait.SpinUntil(() => IsInState(session, s => s.IsWaitingForChanges || s.IsStopped), KeepUpTimeout);
		return true;
	}

	private static bool IsInState(WindowsSession session, Func<WindowsSession, bool> predicate)
	{
		lock (session.SyncRoot)
		{
			return predicate(session);
		}
	}

	private static void DiscardBuffer(ChannelReader<QueuedChange> reader)
	{
		while (reader.TryRead(out _))
		{
			// Discard every buffered change
		}
	}

	private static Task RunDelivery(Func<Task> delivery)
	{
#if NETFRAMEWORK
		// The .NET Framework watcher does not flow the ExecutionContext of the caller to the handlers.
		if (!ExecutionContext.IsFlowSuppressed())
		{
			using (ExecutionContext.SuppressFlow())
			{
				return Task.Run(delivery);
			}
		}
#endif
		return Task.Run(delivery);
	}

	/// <summary>
	///     Reacts like the real watcher when the watched directory itself is deleted or renamed.
	/// </summary>
	/// <returns><see langword="true" />, when the watcher stops watching.</returns>
	/// <remarks>
	///     The <paramref name="error" /> must be raised only after the session stopped, so that a restart from the
	///     <see cref="FileSystemWatcherMockBase.Error" /> handler survives, like in the real watcher.
	/// </remarks>
	private bool StopsOnWatchedDirectoryRemoval(bool failsPendingRead, out Exception? error)
	{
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
	///     The real watcher never watches anything without a path: on Windows it throws.
	/// </summary>
	protected override void FailToStartWithoutPath()
	{
		if (!_fileSystem.Execute.IsNetFramework)
		{
			throw ExceptionFactory.ErrorReadingTheDirectory(_directory);
		}

		// .NET Framework sets the enabled flag before it fails to start.
		_enabled = true;
		throw ExceptionFactory.PathCannotBeEmpty(_fileSystem.Execute);
	}

	/// <summary>
	///     The real watcher cannot watch a directory that was deleted after the path was set: on Windows it throws.
	/// </summary>
	protected override void FailToStartOnMissingDirectory()
	{
		if (_fileSystem.Execute.IsNetFramework)
		{
			// .NET Framework sets the enabled flag before it fails to start.
			_enabled = true;
		}

		throw ExceptionFactory.ErrorReadingTheDirectory(_directory);
	}

	/// <summary>
	///     Windows does not follow symbolic links when it checks that the watched directory exists; it only fails when
	///     it opens the directory to start watching.
	/// </summary>
	protected override bool IsWatchableDirectory(string path)
		=> _fileSystem.Directory.Exists(path);

	#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
	protected override void TriggerRenameNotificationCore(Session session, ChangeDescription item,
		RenamedContext context)
	{
		CheckRenamePremise(context);

		if (context.ComesFromInside)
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
	}

	private sealed class QueuedChange(
		ChangeDescription change,
		string location,
		Removal removal,
		bool failsPendingRead)
	{
		public ChangeDescription Change { get; } = change;

		public string Location { get; } = location;

		public Removal Removal { get; } = removal;

		/// <summary>
		///     A read was pending without any change when the change happened, or the delivery did not start in time
		///     and the handlers are assumed to keep up, so a removal of the watched directory fails it.
		/// </summary>
		public bool FailsPendingRead { get; } = failsPendingRead;
	}

	private sealed class WindowsSession(string fullPath, CancellationToken token) : Session(fullPath, token)
	{
		/// <summary>
		///     The delivery waits for changes, so the next change completes the pending read.
		/// </summary>
		public bool IsReadPending { get; set; } = true;

		/// <summary>
		///     The number of queued changes that belong to a completed read and are delivered in any case.
		/// </summary>
		public int ReadChanges { get; set; }

		/// <summary>
		///     The delivery reported every change and waits for the next one.
		/// </summary>
		public bool IsWaitingForChanges => IsReadPending && ReadChanges == 0;

		/// <summary>
		///     The session starts no read after the first one, see <see cref="_readsOnce" />.
		/// </summary>
		public bool ReadsOnce { get; set; }

		/// <summary>
		///     The first read completed.
		/// </summary>
		public bool HasRead { get; set; }

		/// <summary>
		///     A removal of the watched directory that is delivered outside the order of the buffer.
		/// </summary>
		public QueuedChange? PendingRemoval { get; set; }
	}
}
