// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class WaitForChangedTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	#pragma warning disable MA0018
	public static IEnumerable<(string, Func<IFileSystemWatcher, IWaitForChangedResult>)>
		GetWaitForChangedTimeoutParameters()
	{
		yield return ("foo.dll", fileSystemWatcher
			=> fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Changed, 100));
#if FEATURE_FILESYSTEM_NET_7_OR_GREATER
		yield return ("bar.txt",
				fileSystemWatcher
					=> fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Changed,
						TimeSpan.FromMilliseconds(100))
			);
#endif
	}
	#pragma warning restore MA0018
	[Test]
	[AutoArguments]
	public async Task WaitForChanged_ShouldBlockUntilEventHappens(string path)
	{
		SkipIfBrittleTestsShouldBeSkipped();

		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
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

			using (CancellationTokenSource cts = new(ExpectSuccess))
			{
				cts.Token.Register(() => throw new TimeoutException());
				IWaitForChangedResult result =
					fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Created);
				await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
				await That(result.TimedOut).IsFalse();
				await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
				await That(result.Name).IsEqualTo(path);
				await That(result.OldName).IsNull();
			}
		}
		finally
		{
			ms.Set();
		}
	}

	[Test]
	[MethodDataSource(nameof(GetWaitForChangedTimeoutParameters))]
	public async Task WaitForChanged_Timeout_ShouldReturnTimedOut(string path,
		Func<IFileSystemWatcher, IWaitForChangedResult> callback)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		string fullPath = FileSystem.Path.GetFullPath(path);

		try
		{
			fileSystemWatcher.EnableRaisingEvents = true;
			_ = Task.Run(async () =>
			{
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					while (!ms.IsSet)
					{
						await Task.Delay(10, CancellationToken);
						FileSystem.Directory.CreateDirectory(fullPath);
						FileSystem.Directory.Delete(fullPath);
					}
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			}, CancellationToken);
			IWaitForChangedResult result = callback(fileSystemWatcher);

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

#if FEATURE_FILESYSTEM_NET_7_OR_GREATER
	[Test]
	[Arguments(-2L)]
	[Arguments((long)int.MaxValue + 1)]
	public async Task WaitForChanged_TimeSpanOutOfRange_ShouldThrowArgumentOutOfRangeException(
		long milliseconds)
	{
		TimeSpan timeout = TimeSpan.FromMilliseconds(milliseconds);
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.WaitForChanged(WatcherChangeTypes.All, timeout);
		}

		await That(Act).Throws<ArgumentOutOfRangeException>().WithParamName("timeout");
	}
#endif

	[Test]
	[Arguments(false, true)]
	[Arguments(true, false)]
	public async Task WaitForChanged_ZeroTimeout_ShouldTimeOut(
		bool enabledBeforeWait, bool useTimeSpan)
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.EnableRaisingEvents = enabledBeforeWait;

		IWaitForChangedResult result = WaitForChanged(
			fileSystemWatcher, WatcherChangeTypes.All, 0, useTimeSpan);

		await That(result.TimedOut).IsTrue();
		await That(result.ChangeType).IsEqualTo(0);
		await That(result.Name).IsNull();
		await That(result.OldName).IsNull();
		await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(enabledBeforeWait);
	}

	[Test]
	[Arguments(WatcherChangeTypes.Deleted, false, true)]
	[Arguments(WatcherChangeTypes.Created, true, false)]
	[Arguments(WatcherChangeTypes.Changed, false, true)]
	[Arguments(WatcherChangeTypes.Renamed, true, false)]
	[Arguments(WatcherChangeTypes.All, true, true)]
	[Arguments((WatcherChangeTypes)0, false, false)]
	[Arguments((WatcherChangeTypes)0, true, true)]
	public async Task WaitForChanged_WithoutActivity_ShouldTimeOut(
		WatcherChangeTypes changeType, bool enabledBeforeWait, bool useTimeSpan)
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.EnableRaisingEvents = enabledBeforeWait;

		IWaitForChangedResult result = WaitForChanged(
			fileSystemWatcher, changeType, 1, useTimeSpan);

		await That(result.TimedOut).IsTrue();
		await That(result.ChangeType).IsEqualTo(0);
		await That(result.Name).IsNull();
		await That(result.OldName).IsNull();
		await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(enabledBeforeWait);
	}

	[Test]
	public async Task WaitForChanged_Created_ShouldReturnTheCreatedEntry()
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		IWaitForChangedResult result = await WaitForChangedWhileTriggering(
			fileSystemWatcher, WatcherChangeTypes.Created,
			() => FileSystem.File.WriteAllText(Guid.NewGuid().ToString("N"), null));

		await That(result.TimedOut).IsFalse();
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
		await That(result.Name).IsNotNull();
		await That(result.OldName).IsNull();
	}

	[Test]
	public async Task WaitForChanged_Deleted_ShouldReturnTheDeletedEntry()
	{
		Queue<string> files = new(Enumerable.Range(0, 100).Select(i => $"file{i}.txt"));
		foreach (string file in files)
		{
			FileSystem.File.WriteAllText(file, null);
		}

		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		IWaitForChangedResult result = await WaitForChangedWhileTriggering(
			fileSystemWatcher, WatcherChangeTypes.Deleted,
			() =>
			{
				if (files.Count > 0)
				{
					FileSystem.File.Delete(files.Dequeue());
				}
			});

		await That(result.TimedOut).IsFalse()
			.Because("the trigger only deletes, so even the single read of the .NET Framework contains a deletion");
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Deleted);
		await That(result.Name).IsNotNull();
		await That(result.OldName).IsNull();
	}

	[Test]
	public async Task WaitForChanged_Changed_ShouldReturnTheChangedEntry()
	{
		const string fileName = "foo.txt";
		FileSystem.File.WriteAllText(fileName, null);
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		IWaitForChangedResult result = await WaitForChangedWhileTriggering(
			fileSystemWatcher, WatcherChangeTypes.Changed,
			() => FileSystem.File.AppendAllText(fileName, "text"));

		await That(result.TimedOut).IsFalse();
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Changed);
		await That(result.Name).IsEqualTo(fileName);
		await That(result.OldName).IsNull();
	}

	[Test]
	public async Task WaitForChanged_Renamed_ShouldReturnTheRenamedEntry()
	{
		string[] names = ["foo.txt", "bar.txt"];
		FileSystem.File.WriteAllText(names[0], null);
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		int current = 0;

		IWaitForChangedResult result = await WaitForChangedWhileTriggering(
			fileSystemWatcher, WatcherChangeTypes.Renamed,
			() =>
			{
				int next = 1 - current;
				FileSystem.File.Move(names[current], names[next]);
				current = next;
			});

		await That(result.TimedOut).IsFalse();
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Renamed);
		await That(result.Name).IsNotNull();
		await That(result.OldName).IsNotNull();
		await That(result.Name).IsNotEqualTo(result.OldName);
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task WaitForChanged_ChangeAfterFirstRead_ShouldOnlyBeMissedOnNetFrameworkWhenDisabled(
		bool enabledBeforeWait)
	{
		bool isMissed = Test.IsNetFramework && !enabledBeforeWait;
		FileSystem.File.WriteAllText("b.txt", null);
		using ManualResetEventSlim created = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, _) => created.Set();
		fileSystemWatcher.EnableRaisingEvents = enabledBeforeWait;

		Task<IWaitForChangedResult> task = Task.Run(
			() => fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Deleted, isMissed ? 1000 : ExpectSuccess),
			CancellationToken);
		while (!created.IsSet && !task.IsCompleted)
		{
			FileSystem.File.WriteAllText(Guid.NewGuid().ToString("N"), null);
			await Task.Delay(10, CancellationToken);
		}

		FileSystem.File.Delete("b.txt");
		IWaitForChangedResult result = await task;

		if (isMissed)
		{
			await That(result.TimedOut).IsTrue()
				.Because("the .NET Framework starts only one read when WaitForChanged enables the watcher");
		}
		else
		{
			await That(result.TimedOut).IsFalse();
			await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Deleted);
			await That(result.Name).IsEqualTo("b.txt");
		}

		await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(enabledBeforeWait);
	}

	[Test]
	public async Task WaitForChanged_WithoutPath_ShouldFailToStart()
	{
		List<Exception> errors = [];
		IWaitForChangedResult? result = null;
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();
		fileSystemWatcher.Error += (_, e) => errors.Add(e.GetException());

		Exception? exception = Record.Exception(() =>
		{
			// ReSharper disable once AccessToDisposedClosure
			result = fileSystemWatcher.WaitForChanged(WatcherChangeTypes.All, 100);
		});

#if !FEATURE_FILESYSTEMWATCHER_LINUX_THROWS_WITHOUT_PATH
		if (Test.RunsOnLinux)
		{
			await That(exception).IsNull();
			await That(result!.TimedOut).IsTrue();
			await That(errors).HasSingle()
				.Because("inotify_add_watch fails for the empty path");
			await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
			return;
		}

#endif
		if (Test.IsNetFramework)
		{
			await That(exception).IsExactly<ArgumentException>();
			await That(fileSystemWatcher.EnableRaisingEvents).IsTrue()
				.Because("the exception skips restoring the previous value");
		}
		else if (Test.RunsOnMac || Test.RunsOnLinux)
		{
			await That(exception).IsExactly<ArgumentException>();
			await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
		}
		else
		{
			await That(exception).IsExactly<FileNotFoundException>();
			await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
		}
	}

	#region Helpers

	private static IWaitForChangedResult WaitForChanged(
		IFileSystemWatcher fileSystemWatcher, WatcherChangeTypes changeType,
		int timeoutInMilliseconds, bool useTimeSpan)
	{
#if FEATURE_FILESYSTEM_NET_7_OR_GREATER
		if (useTimeSpan)
		{
			return fileSystemWatcher.WaitForChanged(changeType,
				TimeSpan.FromMilliseconds(timeoutInMilliseconds));
		}
#endif
		return fileSystemWatcher.WaitForChanged(changeType, timeoutInMilliseconds);
	}

	private async Task<IWaitForChangedResult> WaitForChangedWhileTriggering(
		IFileSystemWatcher fileSystemWatcher, WatcherChangeTypes changeType, Action trigger)
	{
		Task<IWaitForChangedResult> task = Task.Run(
			() => fileSystemWatcher.WaitForChanged(changeType, ExpectSuccess),
			CancellationToken);
		while (!task.IsCompleted)
		{
			trigger();
			await Task.Delay(10, CancellationToken);
		}

		return await task;
	}

	#endregion
}
