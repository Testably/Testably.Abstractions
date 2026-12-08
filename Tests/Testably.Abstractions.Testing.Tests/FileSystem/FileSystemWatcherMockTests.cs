// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Testably.Abstractions.Testing.Initializer;

namespace Testably.Abstractions.Testing.Tests.FileSystem;

[NotInParallel(nameof(RealFileSystem))]
public sealed class FileSystemWatcherMockTests : IDisposable
{
	#region Test Setup

	/// <summary>
	///     Default number of messages before the buffer overflows is 64:<br />
	///     <c>internal buffer size / bytes per message = 8192 / 128 = 64</c>
	/// </summary>
	public const int DefaultMaxMessages = 64;

	/// <summary>
	///     Linux before .NET 11 overflows the inotify queue, whose default limit (<c>max_queued_events</c>) is 16384
	///     events, independent of the internal buffer size.
	/// </summary>
	public const int InotifyMaxQueuedEvents = 16384;

	public string BasePath => _directoryCleaner.BasePath;
	public MockFileSystem FileSystem { get; }
	private readonly IDirectoryCleaner _directoryCleaner;

	public FileSystemWatcherMockTests()
	{
		FileSystem = new MockFileSystem();
		_directoryCleaner = FileSystem.SetCurrentDirectoryToEmptyTemporaryDirectory();
		FileSystem.Initialize();
	}

	/// <inheritdoc cref="IDisposable.Dispose()" />
	public void Dispose()
		=> _directoryCleaner.Dispose();

	#endregion

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_ReenabledAfterEventHandlerThrew_ShouldDeliverEventsAgain(
		string path)
	{
		MockFileSystem fileSystem = CreateFileSystem(SimulationMode.Linux);
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		await RaiseEventInThrowingHandler(fileSystem, fileSystemWatcher);
		using ManualResetEventSlim created = new();
		fileSystemWatcher.Created += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				created.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.EnableRaisingEvents = false;
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystem.Directory.CreateDirectory(path);

		await That(created.Wait(10000, TestContext.Current!.Execution.CancellationToken)).IsTrue()
			.Because("disabling and enabling the watcher should restart the delivery that ended when the handler threw");
	}

	[Test]
	[AutoArguments]
	public async Task Error_DefaultTo64Messages_ShouldBeTriggeredWhenBufferOverflows(string path)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		MockFileSystem fileSystem = CreateFileSystem(SimulationMode.Windows);
		fileSystem.Directory.CreateDirectory(path);
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim errorRaised = new();
		ErrorEventArgs? result = null;
		fileSystemWatcher.Error += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				errorRaised.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Deleted += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				release.Wait(10000, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystem.Directory.Delete(path);
		for (int i = 0; i <= DefaultMaxMessages; i++)
		{
			fileSystem.Directory.CreateDirectory($"{i}_{path}");
		}

		release.Set();

		await That(errorRaised.Wait(10000, cancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.GetException()).IsExactly<InternalBufferOverflowException>();
	}

	[Test]
	[AutoArguments(SimulationMode.Windows, 4096, 4096 / 128, false)]
	[AutoArguments(SimulationMode.Windows, 8192, 8192 / 128, false)]
#if CAN_SIMULATE_OTHER_OS && !FEATURE_FILESYSTEMWATCHER_LINUX_READS_ON_DEDICATED_THREAD
	[AutoArguments(SimulationMode.Linux, 4096, InotifyMaxQueuedEvents, true)]
	[AutoArguments(SimulationMode.Linux, 8192, InotifyMaxQueuedEvents, true)]
#endif
	public async Task Error_ShouldBeTriggeredWhenBufferOverflows(
		SimulationMode simulationMode, int internalBufferSize, int maxMessages, bool deliversQueuedChangesFirst,
		string path)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		MockFileSystem fileSystem = CreateFileSystem(simulationMode);
		fileSystem.Directory.CreateDirectory(path);
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim errorRaised = new();
		ErrorEventArgs? result = null;
		int createdCount = 0;
		int createdBeforeError = -1;
		fileSystemWatcher.Error += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				createdBeforeError = Volatile.Read(ref createdCount);
				errorRaised.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Created += (_, _) => Interlocked.Increment(ref createdCount);
		fileSystemWatcher.Deleted += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				blocked.Set();
				release.Wait(30000, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.InternalBufferSize = internalBufferSize;
		fileSystem.Directory.Delete(path);
		await That(blocked.Wait(30000, cancellationToken)).IsTrue();
		for (int i = 0; i <= maxMessages; i++)
		{
			fileSystem.Directory.CreateDirectory($"{i}_{path}");
		}

		await That(errorRaised.Wait(100, cancellationToken)).IsFalse()
			.Because("the platform reports the overflow only after the busy handler returned");
		release.Set();

		await That(errorRaised.Wait(30000, cancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.GetException()).IsExactly<InternalBufferOverflowException>();
		await That(createdBeforeError).IsEqualTo(deliversQueuedChangesFirst ? maxMessages : 0)
			.Because(deliversQueuedChangesFirst
				? "Linux delivers the changes that fit into the inotify queue, independent of the internal buffer "
				  + "size, before it reports the overflow"
				: "Windows discards the buffered changes with the overflow");
	}

	[Test]
	[AutoArguments]
	public async Task Error_WithSynchronizingObject_ShouldBeRaisedThroughTheSynchronizingObject(
		string path)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		const int internalBufferSize = 4096;
		int maxMessages = internalBufferSize / 128;
		MockFileSystem fileSystem = CreateFileSystem(SimulationMode.Windows);
		fileSystem.Directory.CreateDirectory(path);
		RecordingSynchronizeInvoke invoker = new();
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim errorRaised = new();
		int invocationsOfErrorHandler = 0;
		fileSystemWatcher.SynchronizingObject = invoker;
		fileSystemWatcher.Error += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				invocationsOfErrorHandler = invoker.BeginInvokeCount;
				errorRaised.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Deleted += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				release.Wait(30000, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.InternalBufferSize = internalBufferSize;
		fileSystem.Directory.Delete(path);
		for (int i = 0; i <= maxMessages; i++)
		{
			fileSystem.Directory.CreateDirectory($"{i}_{path}");
		}

		release.Set();

		await That(errorRaised.Wait(30000, cancellationToken)).IsTrue();
		await That(invocationsOfErrorHandler).IsGreaterThan(0)
			.Because("the error must be raised through the synchronizing object");
	}

#if FEATURE_FILESYSTEMWATCHER_ADVANCED
	[Test]
	[AutoArguments]
	public async Task Filter_ShouldResetFiltersToOnlyContainASingleValue(
		string[] filters, string expectedFilter)
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		foreach (string filter in filters)
		{
			fileSystemWatcher.Filters.Add(filter);
		}

		await That(fileSystemWatcher.Filters.Count).IsEqualTo(filters.Length);

		fileSystemWatcher.Filter = expectedFilter;

		await That(fileSystemWatcher.Filters.Count).IsEqualTo(1);
		await That(fileSystemWatcher.Filters).HasSingle().Because(expectedFilter);
		await That(fileSystemWatcher.Filter).IsEqualTo(expectedFilter);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task InternalBufferSize_ShouldResetQueue(string path1, string path2)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		Skip.If(true, "Brittle test fails on build system (disabled in #284)");

		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		using ManualResetEventSlim block1 = new();
		using ManualResetEventSlim block2 = new();
		ErrorEventArgs result = null!;
		fileSystemWatcher.Error += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				block1.Set();
				// ReSharper disable once AccessToDisposedClosure
				block2.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Created += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				block1.Wait(100, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.CreateDirectory(path1);
		for (int i = 0; i < DefaultMaxMessages; i++)
		{
			if (block1.IsSet)
			{
				break;
			}

			FileSystem.Directory.CreateDirectory($"{i}_{path1}");
		}

		fileSystemWatcher.InternalBufferSize = 4196;
		FileSystem.Directory.CreateDirectory(path2);
		for (int i = 0; i < 4196 / 128; i++)
		{
			if (block1.IsSet)
			{
				break;
			}

			FileSystem.Directory.CreateDirectory($"{i}_{path2}");
		}

		await That(block2.Wait(100, TestContext.Current!.Execution.CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[Arguments(nameof(IFileSystemWatcher.BeginInit))]
	[Arguments(nameof(IFileSystemWatcher.Dispose))]
	[Arguments(nameof(IFileSystemWatcher.EnableRaisingEvents))]
	[Arguments(nameof(IFileSystemWatcher.EndInit))]
	[Arguments(nameof(IFileSystemWatcher.InternalBufferSize))]
	public async Task MemberThatStopsTheWatcher_AfterEventHandlerThrew_ShouldNotThrow(
		string member)
	{
		MockFileSystem fileSystem = CreateFileSystem(SimulationMode.Linux);
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		await RaiseEventInThrowingHandler(fileSystem, fileSystemWatcher);

		void Act()
		{
			switch (member)
			{
				case nameof(IFileSystemWatcher.BeginInit):
					fileSystemWatcher.BeginInit();
					break;
				case nameof(IFileSystemWatcher.Dispose):
					fileSystemWatcher.Dispose();
					break;
				case nameof(IFileSystemWatcher.EnableRaisingEvents):
					fileSystemWatcher.EnableRaisingEvents = false;
					break;
				case nameof(IFileSystemWatcher.EndInit):
					fileSystemWatcher.EndInit();
					break;
				case nameof(IFileSystemWatcher.InternalBufferSize):
					fileSystemWatcher.InternalBufferSize = 4096;
					break;
			}
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[Arguments(SimulationMode.Windows)]
#if CAN_SIMULATE_OTHER_OS
	[Arguments(SimulationMode.MacOS)]
#endif
	public async Task ThrowingEventHandler_OnWindowsAndMac_ShouldStopWatchingWithoutError(
		SimulationMode simulationMode)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		MockFileSystem fileSystem = CreateFileSystem(simulationMode);
		string marker = Guid.NewGuid().ToString();
		int createdCount = 0;
		int errorCount = 0;
		using ManualResetEventSlim invoked = new();
		using RecordingTraceListener traceListener = new();
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		fileSystemWatcher.Created += (_, _) =>
		{
			Interlocked.Increment(ref createdCount);
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				invoked.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}

			throw new InvalidOperationException(marker);
		};
		fileSystemWatcher.Error += (_, _) => Interlocked.Increment(ref errorCount);
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystem.Directory.CreateDirectory("a");
		await That(invoked.Wait(10000, cancellationToken)).IsTrue();
		await That(await traceListener.WaitForMessage(marker, cancellationToken)).IsTrue()
			.Because("the swallowed exception is written to the trace output");
		fileSystem.Directory.CreateDirectory("b");
		await Task.Delay(100, cancellationToken);

		await That(Volatile.Read(ref createdCount)).IsEqualTo(1)
			.Because("the watcher stopped watching after the handler threw");
		await That(Volatile.Read(ref errorCount)).IsEqualTo(0)
			.Because("the real watcher crashes the process instead of raising the Error event, which the mock "
			         + "does not, so that a test run is not aborted");
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	public async Task ThrowingErrorHandler_OnLinux_ShouldIgnoreTheException()
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		MockFileSystem fileSystem = CreateFileSystem(SimulationMode.Linux);
		string marker = Guid.NewGuid().ToString();
		int errorCount = 0;
		using ManualResetEventSlim errorRaised = new();
		using RecordingTraceListener traceListener = new();
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		fileSystemWatcher.Created += (_, _) => throw new InvalidOperationException("thrown by the Created handler");
		fileSystemWatcher.Error += (_, _) =>
		{
			Interlocked.Increment(ref errorCount);
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				errorRaised.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}

			throw new InvalidOperationException(marker);
		};
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystem.Directory.CreateDirectory("a");
		await That(errorRaised.Wait(10000, cancellationToken)).IsTrue();
		await That(await traceListener.WaitForMessage(marker, cancellationToken)).IsTrue()
			.Because("the real watcher crashes the process before .NET 11, which the mock does not, so that a test "
			         + "run is not aborted, but it writes the swallowed exception to the trace output");
		await Task.Delay(100, cancellationToken);

		await That(Volatile.Read(ref errorCount)).IsEqualTo(1)
			.Because("the exception from the Error handler is not raised again");
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	[Arguments(WatchedDirectoryChange.DeleteRecursively, 3)]
	[Arguments(WatchedDirectoryChange.DeleteRecursively, DefaultMaxMessages + 1)]
	[Arguments(WatchedDirectoryChange.MoveContentOutAndDelete, 3)]
	[Arguments(WatchedDirectoryChange.MoveContentOutAndDelete, DefaultMaxMessages + 1)]
	[Arguments(WatchedDirectoryChange.DeleteRecreateAndDeleteAgain, 3)]
	public async Task RemoveWatchedDirectory_WhileDeliveryIsBlocked_OnWindows_ShouldOnlyReportAccessDenied(
		WatchedDirectoryChange change, int pendingChanges)
	{
		MockFileSystem fileSystem = CreateFileSystem(SimulationMode.Windows);
		string watched = fileSystem.Path.GetFullPath(fileSystem.Path.Combine("parent", "watched-directory"));

		BufferScenario result = await ChangeWatchedDirectoryWhileDeliveryIsBlocked(
			fileSystem, watched, pendingChanges, () => ApplyChange(fileSystem, watched, change), watched,
			AfterExpectation.NotReported);

		await That(result.Errors.Length).IsEqualTo(1)
			.Because("starting the next read fails on the removal, which also wins over an overflow");
		await That(result.Errors[0]).IsExactly<Win32Exception>();
		await That(result.Names).IsEqualTo(["blocking"])
			.Because("the changes that waited for the next read are lost and the recreated directory is not watched");
		await That(result.IsEnabled).IsTrue()
			.Because("no read was pending, so starting the next read fails without clearing the flag");
	}

	[Test]
	public async Task MoveWatchedDirectory_WhileBufferIsFull_OnWindows_ShouldDiscardBufferAndFollowTheMove()
	{
		MockFileSystem fileSystem = CreateFileSystem(SimulationMode.Windows);
		string watched = fileSystem.Path.GetFullPath("watched-directory");
		string moved = fileSystem.Path.GetFullPath("moved");

		BufferScenario result = await ChangeWatchedDirectoryWhileDeliveryIsBlocked(
			fileSystem, watched, DefaultMaxMessages + 1, () => fileSystem.Directory.Move(watched, moved), moved,
			AfterExpectation.Reported);

		await That(result.Errors.Length).IsEqualTo(1);
		await That(result.Errors[0]).IsExactly<InternalBufferOverflowException>();
		await That(result.Names).IsEqualTo(["blocking", "after"])
			.Because("the overflow discards the buffered changes, but the watcher follows the moved directory");
		await That(result.IsEnabled).IsTrue();
	}

#if CAN_SIMULATE_OTHER_OS && !FEATURE_FILESYSTEMWATCHER_LINUX_READS_ON_DEDICATED_THREAD
	[Test]
	public async Task MoveParentOfWatchedDirectory_WhileBufferIsFull_OnLinux_ShouldDeliverNothingAfterTheOverflow()
	{
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.Linux));
		string watched = fileSystem.Path.GetFullPath(fileSystem.Path.Combine("parent", "watched-directory"));
		string moved = fileSystem.Path.GetFullPath(fileSystem.Path.Combine("moved-parent", "watched-directory"));

		BufferScenario result = await ChangeWatchedDirectoryWhileDeliveryIsBlocked(
			fileSystem, watched, InotifyMaxQueuedEvents + 1,
			() => fileSystem.Directory.Move(
				fileSystem.Path.GetFullPath("parent"), fileSystem.Path.GetFullPath("moved-parent")),
			moved, AfterExpectation.NotReported);

		await That(result.Errors.Length).IsEqualTo(1);
		await That(result.Errors[0]).IsExactly<InternalBufferOverflowException>();
		await That(result.Names.Length).IsEqualTo(InotifyMaxQueuedEvents + 1)
			.Because("the queued changes are delivered before the overflow, but nothing after it");
		await That(result.IsAfterReported).IsFalse();
		await That(result.IsEnabled).IsTrue();
	}

	[Test]
	public async Task Error_AfterBufferOverflow_OnLinuxWithIncludeSubdirectories_ShouldRestart()
	{
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.Linux));
		string watched = fileSystem.Path.GetFullPath("watched-directory");

		BufferScenario result = await ChangeWatchedDirectoryWhileDeliveryIsBlocked(
			fileSystem, watched, InotifyMaxQueuedEvents + 1, () => { }, watched, AfterExpectation.ReportedAfterRestart,
			includeSubdirectories: true);

		await That(result.Errors.Length).IsEqualTo(1);
		await That(result.Errors[0]).IsExactly<InternalBufferOverflowException>();
		await That(result.IsAfterReported).IsTrue()
			.Because("the Linux watcher restarts after an overflow to pick up missed subdirectories");
		await That(result.IsEnabled).IsTrue();
	}
#endif

#if CAN_SIMULATE_OTHER_OS
	[Test]
	[Arguments(SimulationMode.MacOS)]
#if FEATURE_FILESYSTEMWATCHER_LINUX_READS_ON_DEDICATED_THREAD
	[Arguments(SimulationMode.Linux)]
#endif
	public async Task Error_WhenHandlerIsBlocked_OnPlatformsWithoutBuffer_ShouldNotBeTriggered(
		SimulationMode simulationMode)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		const int pendingChanges = 100;
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(simulationMode));
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim lastCreated = new();
		int createdCount = 0;
		int errorCount = 0;
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		fileSystemWatcher.InternalBufferSize = 4096;
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			Interlocked.Increment(ref createdCount);
			// ReSharper disable AccessToDisposedClosure
			try
			{
				if (string.Equals(eventArgs.Name, "blocking", StringComparison.Ordinal))
				{
					blocked.Set();
					release.Wait(30000, cancellationToken);
				}
				else if (string.Equals(eventArgs.Name, "last", StringComparison.Ordinal))
				{
					lastCreated.Set();
				}
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
			// ReSharper restore AccessToDisposedClosure
		};
		fileSystemWatcher.Error += (_, _) => Interlocked.Increment(ref errorCount);
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystem.Directory.CreateDirectory("blocking");
		await That(blocked.Wait(10000, cancellationToken)).IsTrue();
		for (int i = 0; i < pendingChanges; i++)
		{
			fileSystem.Directory.CreateDirectory($"pending{i}");
		}

		fileSystem.Directory.CreateDirectory("last");
		release.Set();

		await That(lastCreated.Wait(10000, cancellationToken)).IsTrue();
		await That(Volatile.Read(ref errorCount)).IsEqualTo(0)
			.Because("the platform has no limited buffer between the operating system and the handlers");
		await That(Volatile.Read(ref createdCount)).IsEqualTo(pendingChanges + 2);
	}
#endif

#if CAN_SIMULATE_OTHER_OS && FEATURE_FILESYSTEMWATCHER_MAC_REPORTS_REMOVAL_BEFORE_QUEUED_CHANGES
	[Test]
	[Arguments(WatchedDirectoryChange.DeleteRecursively)]
	[Arguments(WatchedDirectoryChange.Move)]
	[Arguments(WatchedDirectoryChange.MoveParent)]
	public async Task RemoveWatchedDirectory_WhileChangesArePending_OnMac_ShouldDropThemAndReportTheRemoval(
		WatchedDirectoryChange change)
	{
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.MacOS));
		string watched = fileSystem.Path.GetFullPath(fileSystem.Path.Combine("parent", "watched-directory"));

		BufferScenario result = await ChangeWatchedDirectoryWhileDeliveryIsBlocked(
			fileSystem, watched, 10, () => ApplyChange(fileSystem, watched, change), watched,
			AfterExpectation.NotReported);

		await That(result.Errors.Length).IsEqualTo(1);
		await That(result.Errors[0]).IsExactly<DirectoryNotFoundException>();
		await That(result.Names).IsEqualTo(["blocking"])
			.Because("the removal is reported before the pending changes, which are lost");
		await That(result.IsEnabled).IsTrue();
	}
#endif

	[Test]
	[Arguments(SimulationMode.Windows, WatchedDirectoryChange.Move, DefaultMaxMessages)]
#if CAN_SIMULATE_OTHER_OS && !FEATURE_FILESYSTEMWATCHER_REPORTS_MOVED_DIRECTORY
	[Arguments(SimulationMode.Linux, WatchedDirectoryChange.Move, InotifyMaxQueuedEvents)]
#endif
#if CAN_SIMULATE_OTHER_OS
	[Arguments(SimulationMode.Linux, WatchedDirectoryChange.MoveParent, InotifyMaxQueuedEvents)]
#endif
	public async Task MoveWatchedDirectory_WhileBufferIsExactlyFull_ShouldReportQueuedChangesUnderPath(
		SimulationMode simulationMode, WatchedDirectoryChange change, int maxMessages)
	{
		MockFileSystem fileSystem = CreateFileSystem(simulationMode);
		string watched = fileSystem.Path.GetFullPath(fileSystem.Path.Combine("parent", "watched-directory"));

		BufferScenario result = await ChangeWatchedDirectoryWhileDeliveryIsBlocked(
			fileSystem, watched, maxMessages, () => ApplyChange(fileSystem, watched, change),
			LocationAfter(fileSystem, watched, change), AfterExpectation.Reported, expectsError: false,
			deliveredBeforeAfter: $"pending{maxMessages - 1}");

		await That(result.Errors).IsEmpty()
			.Because("the platform raises no event for the move, so it takes no place in the buffer");
		await That(result.Names).IsEqualTo([
			"blocking", ..Enumerable.Range(0, maxMessages).Select(i => $"pending{i}"), "after",
		]).Because("every change is reported relative to the watched path, also the ones queued before the move");
	}

#if CAN_SIMULATE_OTHER_OS && !FEATURE_FILESYSTEMWATCHER_LINUX_HOLDS_NO_MOVE_OUT_BACK
	[Test]
	public async Task MoveContentOutAndDeleteWatchedDirectory_OnLinux_ShouldNotReportTheLastMoveOut()
	{
		const int pendingChanges = 3;
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.Linux));
		string watched = fileSystem.Path.GetFullPath(fileSystem.Path.Combine("parent", "watched-directory"));

		BufferScenario result = await ChangeWatchedDirectoryWhileDeliveryIsBlocked(
			fileSystem, watched, pendingChanges,
			() => ApplyChange(fileSystem, watched, WatchedDirectoryChange.MoveContentOutAndDelete), watched,
			AfterExpectation.NotReported, expectsError: false);

		await That(result.Errors).IsEmpty();
		await That(result.Names.Length).IsEqualTo(2 * (pendingChanges + 1) - 1)
			.Because("the watcher holds the last move out back to pair it with a rename, and the removal of the "
			         + "watched directory, which it ignores, never completes it");
		await That(result.IsAfterReported).IsFalse();
	}

	[Test]
	[Arguments(1)]
	[Arguments(20)]
	public async Task MoveContentOutAndDeleteWatchedDirectory_OnLinux_WhileHandlersAreIdle_ShouldNotReportTheLastMoveOut(
		int files)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.Linux));
		string watched = fileSystem.Path.GetFullPath("watched");
		string outside = fileSystem.Path.GetFullPath("outside");
		fileSystem.Directory.CreateDirectory(watched);
		fileSystem.Directory.CreateDirectory(outside);
		for (int i = 0; i < files; i++)
		{
			fileSystem.File.WriteAllText(fileSystem.Path.Combine(watched, $"f{i}.txt"), "foo");
		}

		ConcurrentQueue<string?> deleted = new();
		using CountdownEvent reported = new(files - 1);
		using IFileSystemWatcher fileSystemWatcher = fileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			deleted.Enqueue(eventArgs.Name);
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				reported.Signal();
			}
			catch (Exception exception) when (exception is ObjectDisposedException or InvalidOperationException)
			{
				// Ignore signals after the test completed or more deliveries than expected
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;

		for (int i = 0; i < files; i++)
		{
			fileSystem.File.Move(fileSystem.Path.Combine(watched, $"f{i}.txt"),
				fileSystem.Path.Combine(outside, $"f{i}.txt"));
		}

		fileSystem.Directory.Delete(watched);

		await That(reported.Wait(10000, cancellationToken)).IsTrue();
		await Task.Delay(100, cancellationToken);
		await That(deleted.ToArray()).IsEqualTo(Enumerable.Range(0, files - 1).Select(i => $"f{i}.txt").ToArray())
			.Because("the watcher holds the last move out back, because the deletion of the watched directory "
			         + "follows within 2 ms, and ignores that deletion before it reports the held back move");
	}

	[Test]
	public async Task MoveOut_OnLinux_WithoutFollowingChange_ShouldBeReportedAsDeleted()
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.Linux));
		string watched = fileSystem.Path.GetFullPath("watched");
		fileSystem.Directory.CreateDirectory(watched);
		fileSystem.Directory.CreateDirectory("outside");
		fileSystem.File.WriteAllText(fileSystem.Path.Combine(watched, "a.txt"), "foo");
		using ManualResetEventSlim deleted = new();
		using IFileSystemWatcher fileSystemWatcher = fileSystem.FileSystemWatcher.New(watched);
		// ReSharper disable once AccessToDisposedClosure
		fileSystemWatcher.Deleted += (_, _) => deleted.Set();
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystem.File.Move(fileSystem.Path.Combine(watched, "a.txt"), fileSystem.Path.GetFullPath("outside/a.txt"));

		await That(deleted.Wait(10000, cancellationToken)).IsTrue()
			.Because("without another change within 2 ms the watcher reports the move out as a deletion");
	}

	[Test]
	public async Task MoveOut_OnLinux_FollowedByChange_ShouldBeReportedBeforeTheChange()
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.Linux));
		string watched = fileSystem.Path.GetFullPath("watched");
		fileSystem.Directory.CreateDirectory(watched);
		fileSystem.Directory.CreateDirectory("outside");
		fileSystem.File.WriteAllText(fileSystem.Path.Combine(watched, "a.txt"), "foo");
		ConcurrentQueue<string> changes = new();
		using ManualResetEventSlim created = new();
		using IFileSystemWatcher fileSystemWatcher = fileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.Deleted += (_, eventArgs) => changes.Enqueue($"Deleted {eventArgs.Name}");
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			changes.Enqueue($"Created {eventArgs.Name}");
			// ReSharper disable once AccessToDisposedClosure
			created.Set();
		};
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystem.File.Move(fileSystem.Path.Combine(watched, "a.txt"), fileSystem.Path.GetFullPath("outside/a.txt"));
		fileSystem.File.WriteAllText(fileSystem.Path.Combine(watched, "b.txt"), "foo");

		await That(created.Wait(10000, cancellationToken)).IsTrue();
		await That(changes.ToArray()).IsEqualTo(["Deleted a.txt", "Created b.txt"])
			.Because("the next change reports the held back move out first");
	}
#endif

	[Test]
	[Arguments(SimulationMode.Windows)]
#if CAN_SIMULATE_OTHER_OS
	[Arguments(SimulationMode.Linux)]
	[Arguments(SimulationMode.MacOS)]
#endif
	public async Task ConcurrentChanges_ShouldEachBeDeliveredOnce(SimulationMode simulationMode)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		const int changes = 400;
		MockFileSystem fileSystem = CreateFileSystem(simulationMode);
		ConcurrentDictionary<string, int> deliveries = new(StringComparer.Ordinal);
		int errorCount = 0;
		using CountdownEvent delivered = new(changes);
		using IFileSystemWatcher fileSystemWatcher =
			fileSystem.FileSystemWatcher.New(fileSystem.Directory.GetCurrentDirectory());
		// 512 messages, so that a bounded buffer cannot overflow.
		fileSystemWatcher.InternalBufferSize = 65536;
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			deliveries.AddOrUpdate(eventArgs.Name!, 1, (_, count) => count + 1);
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				delivered.Signal();
			}
			catch (Exception exception) when (exception is ObjectDisposedException or InvalidOperationException)
			{
				// Ignore signals after the test completed or more deliveries than expected
			}
		};
		fileSystemWatcher.Error += (_, _) => Interlocked.Increment(ref errorCount);
		fileSystemWatcher.EnableRaisingEvents = true;

		Parallel.For(0, changes, new ParallelOptions { CancellationToken = cancellationToken },
			i => fileSystem.Directory.CreateDirectory($"concurrent{i}"));

		await That(delivered.Wait(30000, cancellationToken)).IsTrue();
		await That(Volatile.Read(ref errorCount)).IsEqualTo(0);
		await That(deliveries.Count).IsEqualTo(changes);
		await That(deliveries.Values).All().AreEqualTo(1)
			.Because("concurrent changes must neither be lost nor delivered twice");
	}

	private MockFileSystem CreateFileSystem(SimulationMode simulationMode)
	{
#if CAN_SIMULATE_OTHER_OS
		return new MockFileSystem(o => o.SimulatingOperatingSystem(simulationMode));
#else
		Skip.IfNot(simulationMode == SimulationMode.Windows && Test.RunsOnWindows,
			"Without simulation, the mock follows the host, and .NET Framework only runs on Windows.");
		return FileSystem;
#endif
	}

	/// <summary>
	///     Blocks the delivery in the handler of the first change, creates <paramref name="pendingChanges" />
	///     files, executes <paramref name="change" />, releases the delivery and creates an <c>after</c>
	///     directory below <paramref name="createAfterIn" />.
	/// </summary>
	/// <remarks>
	///     The pending changes are files, because the storage moves a directory in a time that grows with the number
	///     of its child directories, which makes the tests with a full inotify queue slow.
	/// </remarks>
	private static async Task<BufferScenario> ChangeWatchedDirectoryWhileDeliveryIsBlocked(
		MockFileSystem fileSystem, string watched, int pendingChanges, Action change, string createAfterIn,
		AfterExpectation after, bool includeSubdirectories = false, bool expectsError = true,
		string? deliveredBeforeAfter = null)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		fileSystem.Directory.CreateDirectory(watched);
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim errorRaised = new();
		using ManualResetEventSlim afterReported = new();
		using ManualResetEventSlim awaitedDelivered = new(deliveredBeforeAfter == null);
		BufferScenario scenario = new();
		using IFileSystemWatcher fileSystemWatcher = fileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		// Without LastWrite, writing a pending file takes only one place in the buffer.
		fileSystemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName;
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			scenario.AddName(eventArgs.Name);
			// ReSharper disable AccessToDisposedClosure
			try
			{
				if (string.Equals(eventArgs.Name, deliveredBeforeAfter, StringComparison.Ordinal))
				{
					awaitedDelivered.Set();
				}

				if (string.Equals(eventArgs.Name, "blocking", StringComparison.Ordinal))
				{
					blocked.Set();
					release.Wait(30000, cancellationToken);
				}
				else if (eventArgs.Name?.StartsWith("after", StringComparison.Ordinal) == true)
				{
					afterReported.Set();
				}
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
			// ReSharper restore AccessToDisposedClosure
		};
		fileSystemWatcher.Deleted += (_, eventArgs) => scenario.AddName(eventArgs.Name);
		fileSystemWatcher.Error += (_, eventArgs) =>
		{
			scenario.AddError(eventArgs.GetException());
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				errorRaised.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystem.Directory.CreateDirectory(fileSystem.Path.Combine(watched, "blocking"));
		await That(blocked.Wait(10000, cancellationToken)).IsTrue();
		for (int i = 0; i < pendingChanges; i++)
		{
			fileSystem.File.WriteAllText(fileSystem.Path.Combine(watched, $"pending{i}"), "");
		}

		change();
		release.Set();
		if (expectsError)
		{
			await That(errorRaised.Wait(10000, cancellationToken)).IsTrue();
		}

		await That(awaitedDelivered.Wait(10000, cancellationToken)).IsTrue();

		if (after == AfterExpectation.ReportedAfterRestart)
		{
			// A watcher that restarts after the Error event loses the changes until the restart, like the real one.
			for (int attempt = 0; attempt < 10 && !afterReported.IsSet; attempt++)
			{
				fileSystem.Directory.CreateDirectory(fileSystem.Path.Combine(createAfterIn, $"after-{attempt}"));
				afterReported.Wait(100, cancellationToken);
			}
		}
		else
		{
			fileSystem.Directory.CreateDirectory(fileSystem.Path.Combine(createAfterIn, "after"));
			afterReported.Wait(after == AfterExpectation.Reported ? 10000 : 100, cancellationToken);
		}

		scenario.IsEnabled = fileSystemWatcher.EnableRaisingEvents;
		return scenario;
	}

	private static async Task RaiseEventInThrowingHandler(MockFileSystem fileSystem,
		IFileSystemWatcher fileSystemWatcher)
	{
		using ManualResetEventSlim invoked = new();
		void ThrowingHandler(object sender, FileSystemEventArgs e)
		{
			invoked.Set();
			throw new InvalidOperationException("handler failed");
		}

		fileSystemWatcher.Created += ThrowingHandler;
		fileSystemWatcher.EnableRaisingEvents = true;
		CancellationTokenSource deliveryCancellation = (CancellationTokenSource)fileSystemWatcher
			.GetType()
			.GetField("_cancellationTokenSource", BindingFlags.Instance | BindingFlags.NonPublic)!
			.GetValue(fileSystemWatcher)!;
		fileSystem.Directory.CreateDirectory("throwing-handler");
		await That(invoked.Wait(10000, TestContext.Current!.Execution.CancellationToken)).IsTrue();
		fileSystemWatcher.Created -= ThrowingHandler;

		Stopwatch stopwatch = Stopwatch.StartNew();
		while (!IsDisposed(deliveryCancellation) && stopwatch.Elapsed < TimeSpan.FromSeconds(10))
		{
			await Task.Delay(10, TestContext.Current!.Execution.CancellationToken);
		}

		await That(IsDisposed(deliveryCancellation)).IsTrue()
			.Because("the delivery task disposes its token source once it ended because the handler threw");

		static bool IsDisposed(CancellationTokenSource source)
		{
			try
			{
				_ = source.Token;
				return false;
			}
			catch (ObjectDisposedException)
			{
				return true;
			}
		}
	}

#if CAN_SIMULATE_OTHER_OS
	public sealed class EventArgsTests
	{
		[Test]
		[AutoArguments(SimulationMode.Linux)]
		[AutoArguments(SimulationMode.MacOS)]
		[AutoArguments(SimulationMode.Windows)]
		public async Task FileSystemEventArgs_ShouldUseDirectorySeparatorFromSimulatedFileSystem(
			SimulationMode simulationMode, string parentDirectory, string directoryName)
		{
			MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(simulationMode));
			fileSystem.Directory.CreateDirectory(parentDirectory);
			FileSystemEventArgs? result = null;
			string expectedFullPath = fileSystem.Path.GetFullPath(
				fileSystem.Path.Combine(parentDirectory, directoryName));

			using IFileSystemWatcher fileSystemWatcher =
				fileSystem.FileSystemWatcher.New(fileSystem.Path.GetFullPath(parentDirectory));
			using ManualResetEventSlim ms = new();
			fileSystemWatcher.Created += (_, eventArgs) =>
			{
				result = eventArgs;
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					ms.Set();
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			};
			fileSystemWatcher.NotifyFilter = NotifyFilters.DirectoryName;
			fileSystemWatcher.EnableRaisingEvents = true;
			fileSystem.Directory.CreateDirectory(expectedFullPath);
			ms.Wait(30000, TestContext.Current!.Execution.CancellationToken);

			await That(result).IsNotNull();
			await That(result!.FullPath).IsEqualTo(expectedFullPath);
			await That(result.Name).IsEqualTo(directoryName);
			await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
		}
#endif

#if CAN_SIMULATE_OTHER_OS
		[Test]
		[AutoArguments(SimulationMode.Linux)]
		[AutoArguments(SimulationMode.MacOS)]
		[AutoArguments(SimulationMode.Windows)]
		public async Task RenamedEventArgs_ShouldUseDirectorySeparatorFromSimulatedFileSystem(
			SimulationMode simulationMode, string parentDirectory,
			string sourceName, string destinationName)
		{
			MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(simulationMode));
			fileSystem.Directory.CreateDirectory(parentDirectory);
			RenamedEventArgs? result = null;
			string expectedOldFullPath = fileSystem.Path.GetFullPath(
				fileSystem.Path.Combine(parentDirectory, sourceName));
			string expectedFullPath = fileSystem.Path.GetFullPath(
				fileSystem.Path.Combine(parentDirectory, destinationName));
			fileSystem.Directory.CreateDirectory(parentDirectory);
			fileSystem.File.WriteAllText(expectedOldFullPath, "foo");

			using IFileSystemWatcher fileSystemWatcher =
				fileSystem.FileSystemWatcher.New(fileSystem.Path.GetFullPath(parentDirectory));
			using ManualResetEventSlim ms = new();
			fileSystemWatcher.Renamed += (_, eventArgs) =>
			{
				result = eventArgs;
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					ms.Set();
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			};
			fileSystemWatcher.NotifyFilter = NotifyFilters.FileName;
			fileSystemWatcher.EnableRaisingEvents = true;
			fileSystem.File.Move(expectedOldFullPath, expectedFullPath);
			ms.Wait(30000, TestContext.Current!.Execution.CancellationToken);

			await That(result).IsNotNull();
			await That(result!.FullPath).IsEqualTo(expectedFullPath);
			await That(result.Name).IsEqualTo(destinationName);
			await That(result!.OldFullPath).IsEqualTo(expectedOldFullPath);
			await That(result.OldName).IsEqualTo(sourceName);
			await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Renamed);
		}
	}
#endif

	/// <summary>
	///     Whether the <c>after</c> directory, created once the delivery was released, is expected to be reported.
	/// </summary>
	private enum AfterExpectation
	{
		NotReported,
		Reported,
		ReportedAfterRestart,
	}

	public enum WatchedDirectoryChange
	{
		DeleteRecursively,
		DeleteRecreateAndDeleteAgain,
		MoveContentOutAndDelete,
		Move,
		MoveParent,
	}

	/// <summary>
	///     Changes the watched directory <paramref name="watched" /> below its parent directory.
	/// </summary>
	private static void ApplyChange(MockFileSystem fileSystem, string watched, WatchedDirectoryChange change)
	{
		string parent = fileSystem.Path.GetDirectoryName(watched)!;
		string outside = fileSystem.Path.GetFullPath("outside");
		switch (change)
		{
			case WatchedDirectoryChange.DeleteRecursively:
				fileSystem.Directory.Delete(watched, true);
				break;
			case WatchedDirectoryChange.DeleteRecreateAndDeleteAgain:
				fileSystem.Directory.Delete(watched, true);
				fileSystem.Directory.CreateDirectory(fileSystem.Path.Combine(watched, "x"));
				fileSystem.Directory.CreateDirectory(outside);
				fileSystem.Directory.Move(fileSystem.Path.Combine(watched, "x"), fileSystem.Path.Combine(outside, "x"));
				fileSystem.Directory.Delete(watched);
				break;
			case WatchedDirectoryChange.MoveContentOutAndDelete:
				fileSystem.Directory.CreateDirectory(outside);
				foreach (string directory in fileSystem.Directory.GetDirectories(watched))
				{
					fileSystem.Directory.Move(directory,
						fileSystem.Path.Combine(outside, fileSystem.Path.GetFileName(directory)));
				}

				foreach (string file in fileSystem.Directory.GetFiles(watched))
				{
					fileSystem.File.Move(file, fileSystem.Path.Combine(outside, fileSystem.Path.GetFileName(file)));
				}

				fileSystem.Directory.Delete(watched);
				break;
			case WatchedDirectoryChange.Move:
				fileSystem.Directory.Move(watched, LocationAfter(fileSystem, watched, change));
				break;
			case WatchedDirectoryChange.MoveParent:
				fileSystem.Directory.Move(parent,
					fileSystem.Path.GetDirectoryName(LocationAfter(fileSystem, watched, change))!);
				break;
		}
	}

	/// <summary>
	///     The location of the watched directory <paramref name="watched" /> after the <paramref name="change" />.
	/// </summary>
	private static string LocationAfter(MockFileSystem fileSystem, string watched, WatchedDirectoryChange change)
	{
		string parent = fileSystem.Path.GetDirectoryName(watched)!;
		return change switch
		{
			WatchedDirectoryChange.Move => fileSystem.Path.Combine(parent, "moved"),
			WatchedDirectoryChange.MoveParent => fileSystem.Path.Combine(
				fileSystem.Path.GetDirectoryName(parent)!, "moved-parent", fileSystem.Path.GetFileName(watched)),
			_ => watched,
		};
	}

	private sealed class BufferScenario
	{
		private readonly List<Exception> _errors = [];
		private readonly List<string?> _names = [];

		public Exception[] Errors
		{
			get
			{
				lock (_errors)
				{
					return _errors.ToArray();
				}
			}
		}

		public bool IsAfterReported
			=> Array.Exists(Names, name => name?.StartsWith("after", StringComparison.Ordinal) == true);

		public bool IsEnabled { get; set; }

		public string?[] Names
		{
			get
			{
				lock (_names)
				{
					return _names.ToArray();
				}
			}
		}

		public void AddError(Exception exception)
		{
			lock (_errors)
			{
				_errors.Add(exception);
			}
		}

		public void AddName(string? name)
		{
			lock (_names)
			{
				_names.Add(name);
			}
		}
	}

	/// <summary>
	///     Records the trace output while it is registered. The listeners are global, so the tests look for their own
	///     marker instead of expecting only their own messages.
	/// </summary>
	private sealed class RecordingTraceListener : TraceListener
	{
		private readonly ConcurrentQueue<string> _messages = new();

		public RecordingTraceListener()
		{
			Trace.Listeners.Add(this);
		}

		public async Task<bool> WaitForMessage(string marker, CancellationToken cancellationToken)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (stopwatch.Elapsed < TimeSpan.FromSeconds(10))
			{
				if (_messages.Any(message => message.Contains(marker)))
				{
					return true;
				}

				await Task.Delay(10, cancellationToken);
			}

			return false;
		}

		/// <inheritdoc cref="TraceListener.Write(string)" />
		public override void Write(string? message)
			=> _messages.Enqueue(message ?? "");

		/// <inheritdoc cref="TraceListener.WriteLine(string)" />
		public override void WriteLine(string? message)
			=> _messages.Enqueue(message ?? "");

		/// <inheritdoc cref="TraceListener.Dispose(bool)" />
		protected override void Dispose(bool disposing)
		{
			Trace.Listeners.Remove(this);
			base.Dispose(disposing);
		}
	}

	private sealed class RecordingSynchronizeInvoke : ISynchronizeInvoke
	{
		private int _beginInvokeCount;

		public int BeginInvokeCount => Volatile.Read(ref _beginInvokeCount);

		#region ISynchronizeInvoke Members

		/// <inheritdoc cref="ISynchronizeInvoke.InvokeRequired" />
		public bool InvokeRequired => true;

		/// <inheritdoc cref="ISynchronizeInvoke.BeginInvoke(Delegate, object[])" />
		public IAsyncResult BeginInvoke(Delegate method, object?[]? args)
		{
			Interlocked.Increment(ref _beginInvokeCount);
			object? result = method.DynamicInvoke(args);
			return new CompletedAsyncResult(result);
		}

		/// <inheritdoc cref="ISynchronizeInvoke.EndInvoke(IAsyncResult)" />
		public object? EndInvoke(IAsyncResult result)
			=> ((CompletedAsyncResult)result).Result;

		/// <inheritdoc cref="ISynchronizeInvoke.Invoke(Delegate, object[])" />
		public object? Invoke(Delegate method, object?[]? args)
			=> method.DynamicInvoke(args);

		#endregion

		private sealed class CompletedAsyncResult(object? result) : IAsyncResult
		{
			public object? Result { get; } = result;

			#region IAsyncResult Members

			/// <inheritdoc cref="IAsyncResult.AsyncState" />
			public object? AsyncState => null;

			/// <inheritdoc cref="IAsyncResult.AsyncWaitHandle" />
			public WaitHandle AsyncWaitHandle { get; } = new ManualResetEvent(true);

			/// <inheritdoc cref="IAsyncResult.CompletedSynchronously" />
			public bool CompletedSynchronously => true;

			/// <inheritdoc cref="IAsyncResult.IsCompleted" />
			public bool IsCompleted => true;

			#endregion
		}
	}
}
