// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class EnableRaisingEventsTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_SetToFalse_ShouldStop(string path1, string path2)
	{
		FileSystem.Initialize().WithSubdirectory(path1).WithSubdirectory(path2);
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Deleted += (_, _) =>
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
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.Delete(path1);
		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		ms.Reset();

		fileSystemWatcher.EnableRaisingEvents = false;

		FileSystem.Directory.Delete(path2);
		await That(ms.Wait(ExpectTimeout, CancellationToken)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_ShouldBeInitializedAsFalse(string path)
	{
		FileSystem.Initialize().WithSubdirectory(path);
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Deleted += (_, _) =>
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

		FileSystem.Directory.Delete(path);

		await That(ms.Wait(ExpectTimeout, CancellationToken)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_WithoutPath_ShouldNotRaiseEvents(string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();
		fileSystemWatcher.IncludeSubdirectories = true;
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

		_ = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);
		FileSystem.Directory.CreateDirectory(path);

		await That(ms.Wait(ExpectTimeout, CancellationToken)).IsFalse()
			.Because("a watcher without a path never watches anything");
	}

#if FEATURE_FILESYSTEMWATCHER_LINUX_THROWS_WITHOUT_PATH
	[Test]
	public async Task EnableRaisingEvents_WithoutPath_OnLinux_ShouldThrowArgumentException()
	{
		Skip.IfNot(Test.RunsOnLinux);

		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<ArgumentException>()
			.WithHResult(-2147024809).And
			.WithParamName("path");
		await That(fileSystemWatcher.EnableRaisingEvents).IsFalse()
			.Because("since .NET 11 the inotify watcher resolves the full path before it marks the watcher as enabled");
	}
#else
	[Test]
	public async Task EnableRaisingEvents_WithoutPath_OnLinux_ShouldRaiseErrorAndStayEnabled()
	{
		Skip.IfNot(Test.RunsOnLinux);

		List<Exception> errors = [];
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();
		fileSystemWatcher.Error += (_, e) => errors.Add(e.GetException());

		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.EnableRaisingEvents = true;

		await That(errors).HasSingle()
			.Because("inotify_add_watch fails synchronously for the empty path and enabling an enabled watcher again does nothing");
		await That(errors[0]).IsExactly<DirectoryNotFoundException>();
		await That(errors[0].HResult).IsEqualTo(-2147024893);
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_WithoutPath_SetPathAfterwards_ShouldStartListening(
		string path)
	{
		Skip.IfNot(Test.RunsOnLinux || Test.IsNetFramework);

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
		_ = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);

		fileSystemWatcher.Path = BasePath;
		FileSystem.Directory.CreateDirectory(path);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue()
			.Because("the failed start leaves the watcher enabled, so setting the path restarts it");
	}
#endif

	[Test]
	public async Task EnableRaisingEvents_WithoutPath_OnMac_ShouldThrowArgumentException()
	{
		Skip.IfNot(Test.RunsOnMac);

		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<ArgumentException>()
			.WithHResult(-2147024809).And
			.WithParamName("path");
		await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
	}

	[Test]
	public async Task EnableRaisingEvents_WithoutPath_OnNetFramework_ShouldThrowArgumentException()
	{
		Skip.IfNot(Test.IsNetFramework);

		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<ArgumentException>()
			.WithHResult(-2147024809);
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue()
			.Because("the .NET Framework sets the flag before it fails to start");
		await That(Act).DoesNotThrow()
			.Because("enabling an enabled watcher again does nothing");
	}

	[Test]
	public async Task EnableRaisingEvents_WithoutPath_OnWindows_ShouldThrowFileNotFoundException()
	{
		Skip.IfNot(Test.RunsOnWindows && !Test.IsNetFramework);

		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithHResult(-2147024894).And
			.WithMessage("Error reading the  directory.");
		await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_WithDeletedDirectory_OnLinux_ShouldRaiseErrorAndStayEnabled(
		string path)
	{
		Skip.IfNot(Test.RunsOnLinux);

		FileSystem.Initialize().WithSubdirectory(path);
		string fullPath = FileSystem.Path.GetFullPath(path);

		(Exception? error, bool isEnabled) = await StartOnDeletedDirectoryOnLinux(fullPath);

		await That(error).IsExactly<FileNotFoundException>();
		await That(error!.HResult).IsEqualTo(-2147024894);
		await That(error.Message).IsEqualTo($"Could not find file '{fullPath}'.");
		await That(isEnabled).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_WithDeletedDirectoryAsRelativePath_OnLinux_ShouldRaiseError(
		string path)
	{
		Skip.IfNot(Test.RunsOnLinux);

		FileSystem.Initialize().WithSubdirectory(path);

		(Exception? error, bool isEnabled) = await StartOnDeletedDirectoryOnLinux(path);

#if FEATURE_FILESYSTEMWATCHER_LINUX_THROWS_WITHOUT_PATH
		string fullPath = FileSystem.Path.GetFullPath(path);
		await That(error).IsExactly<FileNotFoundException>()
			.Because("since .NET 11 the inotify watcher reports the full path, whose parent exists");
		await That(error!.HResult).IsEqualTo(-2147024894);
		await That(error.Message).IsEqualTo($"Could not find file '{fullPath}'.");
#else
		await That(error).IsExactly<DirectoryNotFoundException>()
			.Because("the parent of a bare relative path is empty, so it does not exist");
		await That(error!.HResult).IsEqualTo(-2147024893);
		await That(error.Message).IsEqualTo($"Could not find a part of the path '{path}'.");
#endif
		await That(isEnabled).IsTrue();
	}

	private async Task<(Exception? Error, bool IsEnabled)> StartOnDeletedDirectoryOnLinux(string path)
	{
		using ManualResetEventSlim ms = new();
		Exception? error = null;
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(path);
		fileSystemWatcher.Error += (_, e) =>
		{
			error = e.GetException();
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
		FileSystem.Directory.Delete(path);

		fileSystemWatcher.EnableRaisingEvents = true;

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		return (error, fileSystemWatcher.EnableRaisingEvents);
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_WithDeletedDirectory_OnMac_ShouldThrowDirectoryNotFoundException(
		string path)
	{
		Skip.IfNot(Test.RunsOnMac);

		FileSystem.Initialize().WithSubdirectory(path);
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(path);
		FileSystem.Directory.Delete(path);

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithHResult(-2147024893).And
			.WithMessage("Could not find a part of the path.");
		await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_WithDeletedDirectory_OnNetFramework_ShouldThrowFileNotFoundException(
		string path)
	{
		Skip.IfNot(Test.IsNetFramework);

		FileSystem.Initialize().WithSubdirectory(path);
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(path);
		FileSystem.Directory.Delete(path);

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithHResult(-2147024894).And
			.WithMessage($"Error reading the {path} directory.");
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue()
			.Because("the .NET Framework sets the flag before it fails to start");
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_WithDeletedDirectory_OnWindows_ShouldThrowFileNotFoundException(
		string path)
	{
		Skip.IfNot(Test.RunsOnWindows && !Test.IsNetFramework);

		FileSystem.Initialize().WithSubdirectory(path);
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(path);
		FileSystem.Directory.Delete(path);

		void Act()
		{
			// ReSharper disable once AccessToDisposedClosure
			fileSystemWatcher.EnableRaisingEvents = true;
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithHResult(-2147024894).And
			.WithMessage($"Error reading the {path} directory.");
		await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_WithDeletedDirectory_ShouldNotStartListening(string path, string fileName)
	{
		FileSystem.Initialize().WithSubdirectory(path);
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(path);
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
		FileSystem.Directory.Delete(path);
		fileSystemWatcher.BeginInit();
		fileSystemWatcher.EnableRaisingEvents = true;

		_ = Record.Exception(() => fileSystemWatcher.EndInit());
		await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(!Test.RunsOnMac)
			.Because("only macOS resets the flag when the watcher fails to start");
		FileSystem.Directory.CreateDirectory(path);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(path, fileName), "foo");

		await That(ms.Wait(ExpectTimeout, CancellationToken)).IsFalse()
			.Because("the watcher could not watch the directory when it was started");
	}

	[Test]
	public async Task EnableRaisingEvents_ToggledManyTimes_ShouldRaiseTheEventOnlyOnce()
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		const string fileName = "file";
		int numberOfEvents = 0;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath, fileName);
		fileSystemWatcher.Created += (_, _) =>
		{
			Interlocked.Increment(ref numberOfEvents);
			try
			{
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		for (int i = 0; i < 100; i++)
		{
			fileSystemWatcher.EnableRaisingEvents = true;
			fileSystemWatcher.EnableRaisingEvents = false;
		}

		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(fileName, null);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await Task.Delay(EnsureTimeout, CancellationToken);
		await That(numberOfEvents).IsEqualTo(1);
	}
}
