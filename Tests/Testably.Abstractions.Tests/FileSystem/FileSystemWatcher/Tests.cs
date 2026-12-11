// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class Tests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task BeginInit_ShouldStopListening(string path)
	{
		FileSystem.Initialize();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystemWatcher.BeginInit();

		fileSystemWatcher.InternalBufferSize = 5000;

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
		try
		{
			_ = Task.Run(async () =>
			{
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					while (!ms.IsSet)
					{
						await Task.Delay(10, CancellationToken);
						FileSystem.Directory.CreateDirectory(path);
						FileSystem.Directory.Delete(path);
					}
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			}, CancellationToken);
			IWaitForChangedResult result =
				fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Created, 250);

			await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
			await That(result.TimedOut).IsTrue();
			await That(result.ChangeType).IsEqualTo(0);
			await That(result.Name).IsNull();
			await That(result.OldName).IsNull();
		}
		finally
		{
			ms.Set();
		}
	}

	[Test]
	public async Task Container_ShouldBeInitializedWithNull()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		await That(fileSystemWatcher.Container).IsNull();
	}

	[Test]
	public async Task Dispose_AfterEnablingDisposedWatcher_ShouldOnlyKeepEnabledOnNetFramework()
	{
		FileSystem.Initialize();
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();
		_ = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);

		Exception? exception = Record.Exception(() => fileSystemWatcher.Dispose());

		await That(exception).IsNull();
		await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(Test.IsNetFramework)
			.Because(".NET Framework only clears the enabled flag of a running watcher");
	}

	[Test]
	public async Task Dispose_DuringInitAfterEnablingDisposedWatcher_ShouldDisable()
	{
		FileSystem.Initialize();
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();
		_ = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);
		fileSystemWatcher.BeginInit();

		fileSystemWatcher.Dispose();

		await That(fileSystemWatcher.EnableRaisingEvents).IsFalse()
			.Because(".NET Framework clears the enabled flag of a suspended watcher, even when it was disposed");
	}

	[Test]
	public async Task Dispose_WhileEventsAreQueued_ShouldDropQueuedEvents()
	{
		const string blockingName = "first";
		const string pendingName = "pending";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.Dispose());

		await That(names).IsEqualTo([blockingName]);
	}

	[Test]
	public async Task EnableRaisingEvents_AfterDispose_ShouldThrowObjectDisposedException()
	{
		FileSystem.Initialize();
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();
		string? expectedObjectName = Test.IsNetFramework
			? nameof(System.IO.FileSystemWatcher)
			: typeof(System.IO.FileSystemWatcher).FullName;

		void Act()
		{
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<ObjectDisposedException>()
			.Whose(x => x.ObjectName, it => it.IsEqualTo(expectedObjectName));
	}

	[Test]
	public async Task EnableRaisingEvents_AfterDispose_ShouldOnlySetEnabledOnNetFramework()
	{
		FileSystem.Initialize();
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();

		Exception? exception = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);

		await That(exception).IsExactly<ObjectDisposedException>();
		await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(Test.IsNetFramework)
			.Because(".NET Framework sets the enabled flag before it checks whether the watcher was disposed");
	}

	[Test]
	public async Task EnableRaisingEvents_SetToFalseAfterEnablingDisposedWatcher_ShouldDisable()
	{
		FileSystem.Initialize();
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();
		_ = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);

		fileSystemWatcher.EnableRaisingEvents = false;

		await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
	}

	[Test]
	public async Task EnableRaisingEvents_WhenDisabledWhileEventsAreQueued_ShouldDropQueuedEvents()
	{
		const string blockingName = "first";
		const string pendingName = "pending";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.EnableRaisingEvents = false);

		await That(names).IsEqualTo([blockingName]);
	}

	[Test]
	public async Task EnableRaisingEvents_WhenEnabledAgainWhileEventsAreQueued_ShouldKeepQueuedEvents()
	{
		const string blockingName = "first";
		const string pendingName = "pending";
		const string markerName = "marker";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.EnableRaisingEvents = true,
			(watched, markerName));

		await That(names).IsEqualTo([blockingName, pendingName, markerName]);
	}

	[Test]
	public async Task EndInit_AfterDisposeAndEnablingDuringInit_ShouldOnlyThrowOnNetFramework()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();
		fileSystemWatcher.BeginInit();
		fileSystemWatcher.EnableRaisingEvents = true;

		Exception? exception = Record.Exception(() => fileSystemWatcher.EndInit());

		if (Test.IsNetFramework)
		{
			await That(exception).IsExactly<ObjectDisposedException>()
				.Because(".NET Framework checks whether the watcher was disposed on every start");
		}
		else
		{
			await That(exception).IsNull()
				.Because(".NET only checks whether the watcher was disposed when EnableRaisingEvents starts it");
		}

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	public async Task EndInit_WithoutBeginInitWhileEventsAreQueued_ShouldKeepQueuedEvents()
	{
		const string blockingName = "first";
		const string pendingName = "pending";
		const string markerName = "marker";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.EndInit(),
			(watched, markerName));

		await That(names).IsEqualTo([blockingName, pendingName, markerName]);
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_ShouldRestartListening(string path)
	{
		FileSystem.Initialize();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.BeginInit();

		fileSystemWatcher.EndInit();

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
		try
		{
			_ = Task.Run(async () =>
			{
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					while (!ms.IsSet)
					{
						await Task.Delay(10, CancellationToken);
						FileSystem.Directory.CreateDirectory(path);
						FileSystem.Directory.Delete(path);
					}
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			}, CancellationToken);
			IWaitForChangedResult result =
				fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Created, ExpectSuccess);

			await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
			await That(result.TimedOut).IsFalse();
		}
		finally
		{
			ms.Set();
		}
	}

	[Test]
	public async Task InternalBufferSize_ChangesExcludedByNotifyFilter_ShouldNotOverflow()
	{
		FileSystem.Initialize();
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim lastCreated = new();
		int errorCount = 0;
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.InternalBufferSize = 4096;
		fileSystemWatcher.NotifyFilter = NotifyFilters.DirectoryName;
		fileSystemWatcher.Created += (_, e) =>
		{
			// ReSharper disable AccessToDisposedClosure
			try
			{
				if (string.Equals(e.Name, "first", StringComparison.Ordinal))
				{
					blocked.Set();
					release.Wait(ExpectSuccess, CancellationToken);
				}
				else if (string.Equals(e.Name, "last", StringComparison.Ordinal))
				{
					lastCreated.Set();
				}
			}
			catch (Exception ex) when (ex is ObjectDisposedException or OperationCanceledException)
			{
				// Ignore exceptions after the test completed
			}
			// ReSharper restore AccessToDisposedClosure
		};
		fileSystemWatcher.Error += (_, _) => Interlocked.Increment(ref errorCount);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.CreateDirectory("first");
		await That(blocked.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		for (int i = 0; i < 100; i++)
		{
			FileSystem.File.WriteAllText($"file-{i}.txt", "content");
		}

		release.Set();
		FileSystem.Directory.CreateDirectory("last");

		await That(lastCreated.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(Volatile.Read(ref errorCount)).IsEqualTo(0)
			.Because("file changes excluded by the NotifyFilter must not fill the internal buffer");
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_WithoutPath_ShouldNotStartListening(string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();
		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.Created += (_, _) => SetIgnoringDisposed(ms);
		fileSystemWatcher.Error += (_, _) => SetIgnoringDisposed(ms);
		fileSystemWatcher.BeginInit();
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystemWatcher.EndInit();
		FileSystem.Directory.CreateDirectory(path);

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse()
			.Because("EndInit only starts a watcher that has a path");

		static void SetIgnoringDisposed(ManualResetEventSlim ms)
		{
			try
			{
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		}
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_WithoutPath_SetPathAfterwards_ShouldStartListening(string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();
		fileSystemWatcher.Created += (_, _) =>
		{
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
		fileSystemWatcher.BeginInit();
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.EndInit();

		fileSystemWatcher.Path = BasePath;
		FileSystem.Directory.CreateDirectory(path);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue()
			.Because("setting the path restarts an enabled watcher");
	}

	[Test]
	public async Task IncludeSubdirectories_WhenChangedWhileEventsAreQueued_ShouldDropQueuedEvents()
	{
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);

		const string blockingName = "first";
		const string pendingName = "pending";
		const string markerName = "marker";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.IncludeSubdirectories = true,
			(watched, markerName));

		await That(names).IsEqualTo([blockingName, markerName]);
	}

	[Test]
	[Arguments(-1, 4096)]
	[Arguments(4095, 4096)]
	[Arguments(4097, 4097)]
	public async Task InternalBufferSize_ShouldAtLeastHave4096Bytes(
		int bytes, int expectedBytes)
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.InternalBufferSize = bytes;

		await That(fileSystemWatcher.InternalBufferSize).IsEqualTo(expectedBytes);
	}

	[Test]
	public async Task InternalBufferSize_WhenSetToSameValueWhileEventsAreQueued_ShouldKeepQueuedEvents()
	{
		const string blockingName = "first";
		const string pendingName = "pending";
		const string markerName = "marker";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.InternalBufferSize =
				fileSystemWatcher.InternalBufferSize,
			(watched, markerName));

		await That(names).IsEqualTo([blockingName, pendingName, markerName]);
	}

	[Test]
	public async Task InternalBufferSize_ShouldNotBeFilledByChangesOutsideTheWatchedPath()
	{
		const int unrelatedChanges = 1000;
		const string firstFolder = "first";
		const string lastFolder = "last";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "watched");
		string unrelated = FileSystem.Path.Combine(BasePath, "unrelated");
		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.Directory.CreateDirectory(unrelated);
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim lastCreated = new();
		List<Exception> errors = [];
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.InternalBufferSize = 4096;
		fileSystemWatcher.IncludeSubdirectories = false;

		fileSystemWatcher.Created += (_, args) =>
		{
			// ReSharper disable AccessToDisposedClosure
			switch (args.Name)
			{
				case firstFolder:
					blocked.Set();
					release.Wait(ExpectSuccess, CancellationToken);
					break;
				case lastFolder:
					lastCreated.Set();
					break;
			}
			// ReSharper restore AccessToDisposedClosure
		};

		fileSystemWatcher.Error += (_, args) =>
		{
			lock (errors)
			{
				errors.Add(args.GetException());
			}
		};

		fileSystemWatcher.EnableRaisingEvents = true;

		try
		{
			FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(watched, firstFolder));
			await That(blocked.Wait(ExpectSuccess, CancellationToken)).IsTrue()
				.Because("the first handler blocks the delivery of events, like a starved thread, while the unrelated changes happen");

			for (int i = 0; i < unrelatedChanges; i++)
			{
				// ReSharper disable once MethodHasAsyncOverload
				FileSystem.File.WriteAllText(FileSystem.Path.Combine(unrelated, $"file-{i}.txt"), "content");
			}
		}
		finally
		{
			release.Set();
		}

		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(watched, lastFolder));

		await That(lastCreated.Wait(ExpectSuccess, CancellationToken)).IsTrue();

		Exception[] reported;

		lock (errors)
		{
			reported = [..errors];
		}

		await That(reported).IsEmpty()
			.Because("the unrelated changes are outside the watched path, so the real file systems never report them to the watcher, and they cannot overflow its buffer");
	}

	[Test]
	public async Task NotifyFilter_WhenChangedWhileEventsAreQueued_ShouldDropQueuedEvents()
	{
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);

		const string blockingName = "first";
		const string pendingName = "pending";
		const string markerName = "marker";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.NotifyFilter =
				NotifyFilters.DirectoryName | NotifyFilters.FileName,
			(watched, markerName));

		await That(names).IsEqualTo([blockingName, markerName]);
	}

	[Test]
	public async Task Path_WhenChangedWhileEventsAreQueued_ShouldDropQueuedEvents()
	{
		const string blockingName = "first";
		const string pendingName = "pending";
		const string markerName = "marker";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		string other = FileSystem.Path.Combine(BasePath, "b");
		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.Directory.CreateDirectory(other);

		string[] names = await CreateWhileDeliveryIsBlocked(
			watched, blockingName, pendingName,
			fileSystemWatcher => fileSystemWatcher.Path = other,
			(other, markerName));

		await That(names).IsEqualTo([blockingName, markerName]);
	}

	[Test]
	public async Task Path_WhenChangedWhileAMoveIsDelivered_ShouldDropTheRemainingEventsOfTheMove()
	{
		Skip.IfNot(Test.RunsOnWindows, "Only Windows reports a move into a subdirectory as Deleted and Created.");

		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		// Longer than the moved path, so that the remaining event would fail against the new path.
		string other = FileSystem.Path.Combine(BasePath, "other-directory-with-a-longer-path");
		string source = FileSystem.Path.Combine(watched, "x");
		string destination = FileSystem.Path.Combine(watched, "sub", "x");
		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(watched, "sub"));
		FileSystem.Directory.CreateDirectory(other);
		FileSystem.File.WriteAllText(source, "");
		using ManualResetEventSlim deleted = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim created = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.Deleted += (_, _) =>
		{
			// ReSharper disable AccessToDisposedClosure
			deleted.Set();
			release.Wait(ExpectSuccess, CancellationToken);
			// ReSharper restore AccessToDisposedClosure
		};
		// ReSharper disable once AccessToDisposedClosure
		fileSystemWatcher.Created += (_, _) => created.Set();
		fileSystemWatcher.EnableRaisingEvents = true;

		try
		{
			FileSystem.File.Move(source, destination);
			await That(deleted.Wait(ExpectSuccess, CancellationToken)).IsTrue();

			fileSystemWatcher.Path = other;
		}
		finally
		{
			release.Set();
		}

		await That(created.Wait(EnsureTimeout, CancellationToken)).IsFalse();
	}

	[Test]
	public async Task Path_WhenSetToSameValueAfterDirectoryWasDeleted_ShouldNotThrow()
	{
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "a");
		FileSystem.Directory.CreateDirectory(watched);
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		FileSystem.Directory.Delete(watched);

		void Act()
		{
			fileSystemWatcher.Path = watched;
		}

		await That(Act).DoesNotThrow();
		await That(fileSystemWatcher.Path).IsEqualTo(watched);
	}

	[Test]
	[Arguments(nameof(IFileSystemWatcher.Path))]
	[Arguments(nameof(IFileSystemWatcher.IncludeSubdirectories))]
	[Arguments(nameof(IFileSystemWatcher.NotifyFilter))]
	[Arguments(nameof(IFileSystemWatcher.InternalBufferSize))]
	[Arguments(nameof(IFileSystemWatcher.EndInit))]
	public async Task Restart_AfterEnablingDisposedWatcher_ShouldOnlyThrowOnNetFramework(string member)
	{
		FileSystem.Initialize();
		string other = FileSystem.Path.Combine(BasePath, "other");
		FileSystem.Directory.CreateDirectory(other);
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();
		_ = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);

		Exception? exception = Record.Exception(() =>
		{
			switch (member)
			{
				case nameof(IFileSystemWatcher.Path):
					fileSystemWatcher.Path = other;
					break;
				case nameof(IFileSystemWatcher.IncludeSubdirectories):
					fileSystemWatcher.IncludeSubdirectories = true;
					break;
				case nameof(IFileSystemWatcher.NotifyFilter):
					fileSystemWatcher.NotifyFilter = NotifyFilters.Size;
					break;
				case nameof(IFileSystemWatcher.InternalBufferSize):
					fileSystemWatcher.InternalBufferSize = 8000;
					break;
				default:
					fileSystemWatcher.EndInit();
					break;
			}
		});

		if (Test.IsNetFramework)
		{
			await That(exception).IsExactly<ObjectDisposedException>()
				.Because("the enabled .NET Framework watcher tries to start again");
			await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
		}
		else
		{
			await That(exception).IsNull()
				.Because("the .NET watcher stayed disabled, so nothing starts it again");
			await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
		}
	}

	[Test]
	public async Task Site_ShouldBeInitializedWithNull()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		await That(fileSystemWatcher.Site).IsNull();
	}

	[Test]
	public async Task Site_ShouldBeWritable()
	{
		ISite site = new MockSite();
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.Site = site;

		await That(fileSystemWatcher.Site).IsEqualTo(site);
	}

	[Test]
	public async Task Site_WithDesignMode_ShouldEnableRaisingEvents()
	{
		ISite site = new MockSite();
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.Site = site;

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	public async Task Site_WithDesignMode_DuringInitialization_ShouldStayEnabledAfterEndInit()
	{
		ISite site = new MockSite();
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.BeginInit();
		fileSystemWatcher.Site = site;
		fileSystemWatcher.EndInit();

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	public async Task SynchronizingObject_ShouldBeInitializedWithNull()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		await That(fileSystemWatcher.SynchronizingObject).IsNull();
	}

	[Test]
	public async Task SynchronizingObject_ShouldBeWritable()
	{
		ISynchronizeInvoke synchronizingObject = new MockSynchronizeInvoke();
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.SynchronizingObject = synchronizingObject;

		await That(fileSystemWatcher.SynchronizingObject).IsEqualTo(synchronizingObject);
	}

	[Test]
	public async Task WaitForChanged_AfterDispose_ShouldThrowAndOnlySetEnabledOnNetFramework()
	{
		FileSystem.Initialize();
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();

		Exception? exception = Record.Exception(() =>
			fileSystemWatcher.WaitForChanged(WatcherChangeTypes.All, 10));

		await That(exception).IsExactly<ObjectDisposedException>()
			.Because("WaitForChanged enables the disabled watcher");
		await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(Test.IsNetFramework)
			.Because(".NET Framework sets the enabled flag before it checks whether the watcher was disposed");
	}

	[Test]
	public async Task WaitForChanged_AfterEnablingDisposedWatcher_ShouldOnlyThrowOnNet()
	{
		FileSystem.Initialize();
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Dispose();
		_ = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);
		IWaitForChangedResult? result = null;

		Exception? exception = Record.Exception(() =>
			result = fileSystemWatcher.WaitForChanged(WatcherChangeTypes.All, 10));

		if (Test.IsNetFramework)
		{
			await That(exception).IsNull()
				.Because("the .NET Framework watcher is already enabled, so WaitForChanged does not start it");
			await That(result?.TimedOut).IsTrue();
		}
		else
		{
			await That(exception).IsExactly<ObjectDisposedException>()
				.Because("the .NET watcher stayed disabled, so WaitForChanged tries to start it");
		}
	}

	/// <summary>
	///     Blocks the delivery of the <paramref name="blockingName" /> event in <paramref name="watched" />, creates
	///     <paramref name="pendingName" /> there and applies <paramref name="change" /> while it is blocked, then
	///     returns the names of all delivered <c>Created</c> events.
	/// </summary>
	/// <remarks>
	///     With a <paramref name="marker" />, the marker is created after the release and its event ends the wait.
	///     Without one (the watcher no longer raises events), the wait ends after <see cref="EnsureTimeout" />.
	/// </remarks>
	private async Task<string[]> CreateWhileDeliveryIsBlocked(
		string watched, string blockingName, string pendingName,
		Action<IFileSystemWatcher> change, (string Parent, string Name)? marker = null)
	{
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim blockingReturned = new();
		using ManualResetEventSlim pendingCreated = new();
		using ManualResetEventSlim markerCreated = new();
		List<string> names = [];
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.IncludeSubdirectories = false;

		fileSystemWatcher.Created += (_, args) =>
		{
			// ReSharper disable AccessToDisposedClosure
			lock (names)
			{
				names.Add(args.Name ?? "");
			}

			if (string.Equals(args.Name, blockingName, StringComparison.Ordinal))
			{
				blocked.Set();
				release.Wait(ExpectSuccess, CancellationToken);
				blockingReturned.Set();
			}
			else if (string.Equals(args.Name, pendingName, StringComparison.Ordinal))
			{
				pendingCreated.Set();
			}
			else if (string.Equals(args.Name, marker?.Name, StringComparison.Ordinal))
			{
				markerCreated.Set();
			}
			// ReSharper restore AccessToDisposedClosure
		};

		fileSystemWatcher.EnableRaisingEvents = true;

		try
		{
			FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(watched, blockingName));
			await That(blocked.Wait(ExpectSuccess, CancellationToken)).IsTrue();

			FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(watched, pendingName));
			change(fileSystemWatcher);
		}
		finally
		{
			release.Set();
		}

		if (marker is { } m)
		{
			FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(m.Parent, m.Name));
			await That(markerCreated.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		}
		else
		{
			await That(blockingReturned.Wait(ExpectSuccess, CancellationToken)).IsTrue();
			await That(pendingCreated.Wait(EnsureTimeout, CancellationToken)).IsFalse()
				.Because("a stopped watcher that kept its queue would deliver the pending event right after the blocking handler returns");
		}

		lock (names)
		{
			return [..names];
		}
	}

	private sealed class MockSite : ISite
	{
		public MockSite()
		{
			Component = new ComponentMock(this);
			Container = new ContainerMock();
		}

		#region ISite Members

		/// <inheritdoc cref="ISite.Component" />
		public IComponent Component { get; }

		/// <inheritdoc cref="ISite.Container" />
		public IContainer Container { get; }

		/// <inheritdoc cref="ISite.DesignMode" />
		public bool DesignMode => true;

		/// <inheritdoc cref="ISite.Name" />
		public string? Name { get; set; } = "";

		/// <inheritdoc cref="ISite.GetService(Type)" />
		public object GetService(Type serviceType)
			=> throw new NotSupportedException();

		#endregion

		private sealed class ContainerMock : IContainer
		{
			#region IContainer Members

			/// <inheritdoc cref="IContainer.Components" />
			public ComponentCollection Components
				=> throw new NotSupportedException();

			/// <inheritdoc cref="IContainer.Add(IComponent?)" />
			public void Add(IComponent? component)
			{
				// Ignore any call in tests
			}

			/// <inheritdoc cref="IContainer.Add(IComponent?, string?)" />
			public void Add(IComponent? component, string? name)
			{
				// Ignore any call in tests
			}

			/// <inheritdoc cref="IDisposable.Dispose()" />
			public void Dispose()
			{
				// Ignore any call in tests
			}

			/// <inheritdoc cref="IContainer.Remove(IComponent?)" />
			public void Remove(IComponent? component)
			{
				// Ignore any call in tests
			}

			#endregion
		}

		private sealed class ComponentMock(ISite site) : IComponent
		{
			#region IComponent Members

			/// <inheritdoc cref="IComponent.Site" />
			public ISite? Site { get; set; } = site;

			/// <inheritdoc cref="IDisposable.Dispose()" />
			public void Dispose()
			{
				// Ignore any call in tests
			}

			#pragma warning disable CS0067 // Event is required by the interface
			/// <inheritdoc cref="IComponent.Disposed" />
			public event EventHandler? Disposed;
			#pragma warning restore CS0067

			#endregion
		}
	}

	private sealed class MockSynchronizeInvoke : ISynchronizeInvoke
	{
		#region ISynchronizeInvoke Members

		/// <inheritdoc cref="ISynchronizeInvoke.InvokeRequired" />
		public bool InvokeRequired
			=> true;

		/// <inheritdoc cref="ISynchronizeInvoke.BeginInvoke(Delegate, object[])" />
		public IAsyncResult BeginInvoke(Delegate method, object?[]? args)
			=> throw new NotSupportedException();

		/// <inheritdoc cref="ISynchronizeInvoke.EndInvoke(IAsyncResult)" />
		public object EndInvoke(IAsyncResult result)
			=> throw new NotSupportedException();

		/// <inheritdoc cref="ISynchronizeInvoke.Invoke(Delegate, object[])" />
		// ReSharper disable once ReturnTypeCanBeNotNullable
		public object? Invoke(Delegate method, object?[]? args)
			=> throw new NotSupportedException();

		#endregion
	}
}
