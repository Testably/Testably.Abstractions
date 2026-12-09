// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.ComponentModel;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class NotifyFiltersTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task NotifyFilter_AppendFile_ShouldNotNotifyOnOtherFilters(string fileName)
	{
		// This test is brittle on MacOS
		Skip.If(Test.RunsOnMac);

		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Changed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = NotifyFilters.DirectoryName |
		                                 NotifyFilters.FileName;
		if (!Test.RunsOnMac)
		{
			fileSystemWatcher.NotifyFilter |= NotifyFilters.CreationTime;
		}

		if (!Test.RunsOnLinux)
		{
			fileSystemWatcher.NotifyFilter |= NotifyFilters.Security;
		}
		else
		{
			fileSystemWatcher.NotifyFilter |= NotifyFilters.Attributes;
		}

		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.AppendAllText(fileName, "foo");

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(NotifyFilters.CreationTime)]
	[AutoArguments(NotifyFilters.LastAccess)]
	[AutoArguments(NotifyFilters.LastWrite)]
	[AutoArguments(NotifyFilters.Security)]
	[AutoArguments(NotifyFilters.Size)]
	public async Task NotifyFilter_AppendFile_ShouldTriggerChangedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string fileName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();
		if (!Test.RunsOnLinux)
		{
			Skip.If(notifyFilter == NotifyFilters.Security,
				"`Security` is only set on Linux");
		}

		if (!Test.RunsOnMac)
		{
			Skip.If(notifyFilter == NotifyFilters.CreationTime,
				"`CreationTime` is only set on MAC");
		}

		if (Test.RunsOnWindows)
		{
			Skip.If(notifyFilter == NotifyFilters.LastAccess,
				"`LastAccess` is not consistently set on the real file system.");
		}

		FileSystem.Initialize();
		FileSystem.File.WriteAllText(fileName, null);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Changed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.AppendAllText(fileName, "foo");

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(fileName));
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Changed);
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(fileName));
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_CreateDirectory_ShouldNotNotifyOnOtherFilters(string path)
	{
		// This test is brittle on MacOS
		Skip.If(Test.RunsOnMac);

		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = NotifyFilters.Attributes |
		                                 NotifyFilters.CreationTime |
		                                 NotifyFilters.FileName |
		                                 NotifyFilters.LastAccess |
		                                 NotifyFilters.LastWrite |
		                                 NotifyFilters.Security |
		                                 NotifyFilters.Size;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.CreateDirectory(path);

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(NotifyFilters.DirectoryName)]
	public async Task NotifyFilter_CreateDirectory_ShouldTriggerCreatedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string path)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.CreateDirectory(path);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(path));
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(path));
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_CreateFile_ShouldNotNotifyOnOtherFilters(string path)
	{
		// This test is brittle on MacOS
		Skip.If(Test.RunsOnMac);

		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = NotifyFilters.Attributes |
		                                 NotifyFilters.CreationTime |
		                                 NotifyFilters.DirectoryName |
		                                 NotifyFilters.LastAccess |
		                                 NotifyFilters.LastWrite |
		                                 NotifyFilters.Security |
		                                 NotifyFilters.Size;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(path, "foo");

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(NotifyFilters.FileName)]
	public async Task NotifyFilter_CreateFile_ShouldTriggerCreatedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string path)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(path, "foo");

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(path));
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(path));
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_DeleteDirectory_ShouldNotNotifyOnOtherFilters(string path)
	{
		// This test is brittle on MacOS
		Skip.If(Test.RunsOnMac);

		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize().WithSubdirectory(path);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = NotifyFilters.Attributes |
		                                 NotifyFilters.CreationTime |
		                                 NotifyFilters.FileName |
		                                 NotifyFilters.LastAccess |
		                                 NotifyFilters.LastWrite |
		                                 NotifyFilters.Security |
		                                 NotifyFilters.Size;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(path);

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(NotifyFilters.DirectoryName)]
	public async Task NotifyFilter_DeleteDirectory_ShouldTriggerDeletedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string path)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize().WithSubdirectory(path);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(path);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(path));
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Deleted);
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(path));
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_DeleteFile_ShouldNotNotifyOnOtherFilters(string path)
	{
		// This test is brittle on MacOS
		Skip.If(Test.RunsOnMac);
		
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize().WithFile(path);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = NotifyFilters.Attributes |
		                                 NotifyFilters.CreationTime |
		                                 NotifyFilters.DirectoryName |
		                                 NotifyFilters.LastAccess |
		                                 NotifyFilters.LastWrite |
		                                 NotifyFilters.Security |
		                                 NotifyFilters.Size;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Delete(path);

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(NotifyFilters.FileName)]
	public async Task NotifyFilter_DeleteFile_ShouldTriggerDeletedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string path)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize().WithFile(path);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Delete(path);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(path));
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Deleted);
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(path));
	}

	[Test]
	public async Task NotifyFilter_InvalidValue_ShouldThrowArgumentException()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		void Act()
		{
			fileSystemWatcher.NotifyFilter = (NotifyFilters)0x8000;
		}

		if (Test.IsNetFramework)
		{
			await That(Act).ThrowsExactly<InvalidEnumArgumentException>()
				.WithParamName("value").And
				.WithMessage(
					$"The value of argument 'value' (32768) is invalid for Enum type 'NotifyFilters'.{Environment.NewLine}Parameter name: value");
		}
		else
		{
			await That(Act).ThrowsExactly<ArgumentException>()
				.WithParamName(null).And
				.WithMessage(
					"The value of argument 'value' (32768) is invalid for Enum type 'NotifyFilters'.");
		}
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_MoveFile_DifferentDirectories_ShouldNotifyOnLinuxOrMac(
		string sourcePath, string sourceName,
		string destinationPath, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();
		Skip.If(Test.RunsOnWindows);

		FileSystem.Initialize()
			.WithSubdirectory(sourcePath).Initialized(s => s
				.WithFile(sourceName))
			.WithSubdirectory(destinationPath);
		RenamedEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Renamed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Move(
			FileSystem.Path.Combine(sourcePath, sourceName),
			FileSystem.Path.Combine(destinationPath, destinationName));

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.ChangeType).IsEqualTo(WatcherChangeTypes.Renamed);
		await That(result.FullPath)
			.IsEqualTo(FileSystem.Path.Combine(BasePath, destinationPath, destinationName));
		await That(result.Name)
			.IsEqualTo(FileSystem.Path.Combine(destinationPath, destinationName));
		await That(result.OldFullPath)
			.IsEqualTo(FileSystem.Path.Combine(BasePath, sourcePath, sourceName));
		await That(result.OldName).IsEqualTo(FileSystem.Path.Combine(sourcePath, sourceName));
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_MoveFile_DifferentDirectories_ShouldNotNotify_OnWindows(
		string sourcePath, string sourceName,
		string destinationPath, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.Initialize()
			.WithSubdirectory(sourcePath).Initialized(s => s
				.WithFile(sourceName))
			.WithSubdirectory(destinationPath);
		RenamedEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Renamed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Move(
			FileSystem.Path.Combine(sourcePath, sourceName),
			FileSystem.Path.Combine(destinationPath, destinationName));

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(true)]
	[AutoArguments(false)]
	public async Task NotifyFilter_MoveFileOutOfTheWatchedDirectory_ShouldTriggerDeleted_OnWindows(
		bool includeSubdirectories, string sourcePath, string sourceName,
		string destinationPath, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.Initialize()
			.WithSubdirectory(sourcePath).Initialized(s => s
				.WithFile(sourceName))
			.WithSubdirectory(destinationPath);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(sourcePath);
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Move(
			FileSystem.Path.Combine(sourcePath, sourceName),
			FileSystem.Path.Combine(destinationPath, destinationName));

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.ChangeType).IsEqualTo(WatcherChangeTypes.Deleted);
		await That(result.FullPath).IsEqualTo(FileSystem.Path.Combine(sourcePath, sourceName));
		await That(result.Name).IsEqualTo(sourceName);
	}

	[Test]
	[AutoArguments(true)]
	[AutoArguments(false)]
	public async Task NotifyFilter_MoveFileInToTheWatchedDirectory_ShouldTriggerCreated_OnWindows(
		bool includeSubdirectories, string sourcePath, string sourceName,
		string destinationPath, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.Initialize()
			.WithSubdirectory(sourcePath).Initialized(s => s
				.WithFile(sourceName))
			.WithSubdirectory(destinationPath);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(destinationPath);
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Move(
			FileSystem.Path.Combine(sourcePath, sourceName),
			FileSystem.Path.Combine(destinationPath, destinationName));

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
		await That(result.FullPath).IsEqualTo(FileSystem.Path.Combine(destinationPath, destinationName));
		await That(result.Name).IsEqualTo(destinationName);
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_MoveFile_ShouldNotNotifyOnOtherFilters(
		string sourceName, string destinationName)
	{
		// This test is brittle on MacOS
		Skip.If(Test.RunsOnMac);

		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystem.File.WriteAllText(sourceName, null);
		RenamedEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Renamed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = NotifyFilters.Attributes |
		                                 NotifyFilters.CreationTime |
		                                 NotifyFilters.DirectoryName |
		                                 NotifyFilters.LastAccess |
		                                 NotifyFilters.LastWrite |
		                                 NotifyFilters.Security |
		                                 NotifyFilters.Size;

		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Move(sourceName, destinationName);

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(NotifyFilters.FileName)]
	public async Task NotifyFilter_MoveFile_ShouldTriggerRenamedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string sourceName, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystem.File.WriteAllText(sourceName, "foo");
		RenamedEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Renamed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.Move(sourceName, destinationName);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.ChangeType).IsEqualTo(WatcherChangeTypes.Renamed);
		await That(result.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(destinationName));
		await That(result.OldFullPath).IsEqualTo(FileSystem.Path.GetFullPath(sourceName));
		await That(result.OldName).IsEqualTo(FileSystem.Path.GetFileName(sourceName));
	}

	[Test]
	[AutoArguments(NotifyFilters.DirectoryName)]
	public async Task NotifyFilter_MoveDirectory_ShouldTriggerRenamedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string sourceName, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystem.Directory.CreateDirectory(sourceName);
		RenamedEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Renamed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Move(sourceName, destinationName);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.ChangeType).IsEqualTo(WatcherChangeTypes.Renamed);
		await That(result.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(destinationName));
		await That(result.OldFullPath).IsEqualTo(FileSystem.Path.GetFullPath(sourceName));
		await That(result.OldName).IsEqualTo(FileSystem.Path.GetFileName(sourceName));
	}

	[Test]
	[AutoArguments(NotifyFilters.DirectoryName, true)]
	[AutoArguments(NotifyFilters.DirectoryName, false)]
	public async Task NotifyFilter_MoveDirectoryOutOfTheWatchedDirectory_ShouldTriggerDeletedEventOnNotifyFilters_OnWindows(
		NotifyFilters notifyFilter, bool includeSubdirectories, string sourceName, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.Initialize().WithSubdirectory("watched");
		var sourcePath = FileSystem.Path.Combine("watched", sourceName);
		FileSystem.Directory.CreateDirectory(sourcePath);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New("watched");
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Move(sourcePath, destinationName);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.ChangeType).IsEqualTo(WatcherChangeTypes.Deleted);
		await That(result.FullPath).IsEqualTo(sourcePath);
		await That(result.Name).IsEqualTo(sourceName);
	}

	[Test]
	[AutoArguments(NotifyFilters.DirectoryName, true)]
	[AutoArguments(NotifyFilters.DirectoryName, false)]
	public async Task NotifyFilter_MoveDirectoryInToTheWatchedDirectory_ShouldTriggerCreatedEventOnNotifyFilters_OnWindows(
		NotifyFilters notifyFilter, bool includeSubdirectories, string sourceName, string destinationName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.Initialize().WithSubdirectory("watched");
		var destinationPath = FileSystem.Path.Combine("watched", destinationName);
		FileSystem.Directory.CreateDirectory(sourceName);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New("watched");
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Move(sourceName, destinationPath);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
		await That(result.FullPath).IsEqualTo(destinationPath);
		await That(result.Name).IsEqualTo(destinationName);
	}

	[Test]
	[AutoArguments]
	public async Task NotifyFilter_WriteFile_ShouldNotNotifyOnOtherFilters(string fileName)
	{
		// This test is brittle on MacOS
		Skip.If(Test.RunsOnMac);

		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize();
		FileSystem.File.WriteAllText(fileName, null);
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Changed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = NotifyFilters.DirectoryName |
		                                 NotifyFilters.FileName;
		if (!Test.RunsOnMac)
		{
			fileSystemWatcher.NotifyFilter |= NotifyFilters.CreationTime;
		}

		if (!Test.RunsOnLinux)
		{
			fileSystemWatcher.NotifyFilter |= NotifyFilters.Security;
		}
		else
		{
			fileSystemWatcher.NotifyFilter |= NotifyFilters.Attributes;
		}

		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(fileName, "foo");

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[AutoArguments(NotifyFilters.CreationTime)]
	[AutoArguments(NotifyFilters.LastAccess)]
	[AutoArguments(NotifyFilters.LastWrite)]
	[AutoArguments(NotifyFilters.Security)]
	[AutoArguments(NotifyFilters.Size)]
	public async Task NotifyFilter_WriteFile_ShouldTriggerChangedEventOnNotifyFilters(
		NotifyFilters notifyFilter, string fileName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		if (!Test.RunsOnLinux)
		{
			Skip.If(notifyFilter == NotifyFilters.Security,
				"`Security` is only set on Linux");
		}

		if (!Test.RunsOnMac)
		{
			Skip.If(notifyFilter == NotifyFilters.CreationTime,
				"`CreationTime` is only set on MAC");
		}

		if (Test.RunsOnWindows)
		{
			Skip.If(notifyFilter == NotifyFilters.LastAccess,
				"`LastAccess` is not consistently set on the real file system.");
		}

		FileSystem.Initialize();
		FileSystemEventArgs? result = null;
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Changed += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.NotifyFilter = notifyFilter;
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(fileName, "foo");

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.FullPath).IsEqualTo(FileSystem.Path.GetFullPath(fileName));
		await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Changed);
		await That(result.Name).IsEqualTo(FileSystem.Path.GetFileName(fileName));
	}

	[Test]
	[Arguments(WatcherChangeTypes.Created)]
	[Arguments(WatcherChangeTypes.Deleted)]
	public async Task NotifyFilter_ChangedWhileEnabled_ShouldKeepRaisingEvents(
		WatcherChangeTypes changeType)
	{
		const string fileName = "file";
		if (changeType == WatcherChangeTypes.Deleted)
		{
			FileSystem.File.WriteAllText(fileName, null);
		}

		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath, fileName);
		fileSystemWatcher.Subscribe(changeType, () =>
		{
			try
			{
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		});
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystemWatcher.NotifyFilter = NotifyFilters.FileName;
		if (changeType == WatcherChangeTypes.Created)
		{
			FileSystem.File.WriteAllText(fileName, null);
		}
		else
		{
			FileSystem.File.Delete(fileName);
		}

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task NotifyFilter_NameOfOtherKind_ShouldNotTriggerAnyEvent(bool isDirectory)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		const string existing = "existing";
		const string source = "source";
		CreateEntry(existing, isDirectory);
		CreateEntry(source, isDirectory);
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath, "*");
		sut.NotifyFilter = isDirectory ? NotifyFilters.FileName : NotifyFilters.DirectoryName;
		using FileSystemWatcherRecorder recorder = new(sut);
		sut.EnableRaisingEvents = true;

		CreateEntry("other", isDirectory);
		SetLastWriteTime(existing, isDirectory);
		if (isDirectory)
		{
			FileSystem.Directory.Delete("other");
			FileSystem.Directory.Move(source, "destination");
		}
		else
		{
			FileSystem.File.Delete("other");
			FileSystem.File.Move(source, "destination");
		}

		bool result = await recorder.WaitUntil(events => events.Length > 0, EnsureTimeout,
			CancellationToken);
		await That(result).IsFalse().Because("only the other kind of entry was changed");
	}

	private void CreateEntry(string name, bool isDirectory)
	{
		if (isDirectory)
		{
			FileSystem.Directory.CreateDirectory(name);
		}
		else
		{
			FileSystem.File.WriteAllText(name, null);
		}
	}

	private void SetLastWriteTime(string name, bool isDirectory)
	{
		DateTime time = DateTime.UtcNow.AddSeconds(10);
		if (isDirectory)
		{
			FileSystem.Directory.SetLastWriteTimeUtc(name, time);
		}
		else
		{
			FileSystem.File.SetLastWriteTimeUtc(name, time);
		}
	}
}
