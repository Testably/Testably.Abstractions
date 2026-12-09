// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.IO;
using System.Threading;
#if FEATURE_FILESYSTEMWATCHER_ADVANCED
using System.Collections.Generic;
using System.Linq;
#endif

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class FilterTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Filter_Matching_ShouldTriggerNotification(string path)
	{
		FileSystem.Initialize().WithSubdirectory(path);
		using ManualResetEventSlim ms = new();
		FileSystemEventArgs? result = null;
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
		fileSystemWatcher.Filter = path;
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
	public async Task Filter_NotMatching_ShouldNotTriggerNotification(
		string path, string filter)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Initialize().WithSubdirectory(path);
		using ManualResetEventSlim ms = new();
		FileSystemEventArgs? result = null;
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
		fileSystemWatcher.Filter = filter;
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.Delete(path);
		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();

		await That(result).IsNull();
	}

#if FEATURE_FILESYSTEMWATCHER_ADVANCED
	[Test]
	[AutoArguments]
	public async Task Filters_ShouldMatchAnyOfTheSpecifiedFilters(
		string[] filteredPaths, string[] otherPaths)
	{
		foreach (string path in otherPaths.Concat(filteredPaths))
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		CountdownEvent ms = new(filteredPaths.Length);
		List<FileSystemEventArgs> results = [];
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Deleted += (_, eventArgs) =>
		{
			results.Add(eventArgs);
			ms.Signal();
		};
		foreach (string filter in filteredPaths)
		{
			fileSystemWatcher.Filters.Add(filter);
		}

		fileSystemWatcher.EnableRaisingEvents = true;
		foreach (string path in otherPaths.Concat(filteredPaths))
		{
			FileSystem.Directory.Delete(path);
		}

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();

		foreach (string path in otherPaths)
		{
			await That(results).DoesNotContain(f => string.Equals(
				f.FullPath,
				FileSystem.Path.GetFullPath(path),
				StringComparison.Ordinal));
		}

		foreach (string path in filteredPaths)
		{
			await That(results).Contains(f => string.Equals(
				f.FullPath,
				FileSystem.Path.GetFullPath(path),
				StringComparison.Ordinal));
		}
	}
#endif

	[Test]
	public async Task Filter_Default_ShouldDependOnFramework()
	{
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);

		await That(fileSystemWatcher.Filter).IsEqualTo(Test.IsNetFramework ? "*.*" : "*");
	}

	[Test]
	[Arguments("")]
	[Arguments("*.*")]
	public async Task Filter_SetToEmptyOrAllFiles_ShouldBeNormalizedDependingOnFramework(string filter)
	{
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.Filter = filter;

		await That(fileSystemWatcher.Filter).IsEqualTo(Test.IsNetFramework ? "*.*" : "*");
	}

	[Test]
	public async Task Filter_AllFiles_ShouldMatchFileWithoutExtension()
	{
		FileSystem.Initialize();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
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
		fileSystemWatcher.Filter = "*.*";
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText("foo", "bar");

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
	}

	[Test]
	public async Task Filter_WithDosDot_ShouldOnlyMatchADotOnNetFramework()
	{
		FileSystem.Initialize();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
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
		fileSystemWatcher.Filter = "foo\"txt";
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText("foo.txt", "bar");

		if (Test.IsNetFramework)
		{
			await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue()
				.Because("the .NET Framework matches with the Win32 rules, where '\"' matches a dot");
		}
		else
		{
			await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse()
				.Because("since .NET Core '\"' is a literal character in the filter");
		}
	}

	[Test]
	public async Task New_WithNullFilter_ShouldThrowArgumentNullException()
	{
		void Act()
		{
			_ = FileSystem.FileSystemWatcher.New(BasePath, null!);
		}

		await That(Act).Throws<ArgumentNullException>().WithParamName("filter");
	}

#if FEATURE_FILESYSTEMWATCHER_ADVANCED
	[Test]
	[Arguments(WatcherChangeTypes.Created, false)]
	[Arguments(WatcherChangeTypes.Created, true)]
	[Arguments(WatcherChangeTypes.Deleted, false)]
	[Arguments(WatcherChangeTypes.Deleted, true)]
	public async Task Filters_ShouldOnlyTriggerForEntriesMatchingAnyFilter(
		WatcherChangeTypes changeType, bool isDirectory)
	{
		string[] matching = ["first", "second"];
		string[] all = ["other", .. matching];
		if (changeType == WatcherChangeTypes.Deleted)
		{
			foreach (string name in all)
			{
				CreateEntry(name, isDirectory);
			}
		}

		using ManualResetEventSlim ms = new();
		List<string> results = [];
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		foreach (string filter in matching)
		{
			fileSystemWatcher.Filters.Add(filter);
		}

		FileSystemEventHandler handler = (_, eventArgs) =>
		{
			lock (results)
			{
				results.Add(eventArgs.Name!);
				if (results.Count >= matching.Length)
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
				}
			}
		};
		if (changeType == WatcherChangeTypes.Created)
		{
			fileSystemWatcher.Created += handler;
		}
		else
		{
			fileSystemWatcher.Deleted += handler;
		}

		fileSystemWatcher.EnableRaisingEvents = true;
		foreach (string name in all)
		{
			if (changeType == WatcherChangeTypes.Created)
			{
				CreateEntry(name, isDirectory);
			}
			else if (isDirectory)
			{
				FileSystem.Directory.Delete(name);
			}
			else
			{
				FileSystem.File.Delete(name);
			}
		}

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();

		string[] snapshot;
		lock (results)
		{
			snapshot = results.ToArray();
		}

		await That(snapshot).IsEqualTo(matching).InAnyOrder();
	}

	[Test]
	public async Task Filters_AddedToTheFilterOfTheConstructor_ShouldMatchBothFilters()
	{
		using ManualResetEventSlim ms = new();
		List<string> results = [];
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath, "first");
		fileSystemWatcher.Filters.Add("second");
		fileSystemWatcher.Created += (_, eventArgs) =>
		{
			lock (results)
			{
				results.Add(eventArgs.Name!);
				if (results.Count >= 2)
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
				}
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.CreateDirectory("other");
		FileSystem.Directory.CreateDirectory("first");
		FileSystem.Directory.CreateDirectory("second");

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();

		string[] snapshot;
		lock (results)
		{
			snapshot = results.ToArray();
		}

		await That(snapshot).IsEqualTo(["first", "second"]).InAnyOrder();
	}
#endif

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
}
