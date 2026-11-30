using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class WatchedDirectoryTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task DeleteWatchedDirectory_ShouldReactLikeThePlatform(string path)
	{
		FileSystem.Initialize().WithSubdirectory(path);
		string fullPath = FileSystem.Path.GetFullPath(path);
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(fullPath);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(fullPath);

		await ThatTheWatchedDirectoryRemovalIsReported(fileSystemWatcher, recorder, fullPath, true);
	}

	[Test]
	[AutoArguments]
	public async Task DeleteWatchedDirectory_Recursive_ShouldReportContentFirst(string path, string fileName)
	{
		Skip.If(Test.RunsOnMac, "macOS does not report the content of a deleted watched directory");

		FileSystem.Initialize().WithSubdirectory(path);
		string fullPath = FileSystem.Path.GetFullPath(path);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(fullPath, fileName), "foo");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(fullPath);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(fullPath, true);

		await That(recorder.Deleted.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(recorder.Changes).Contains($"Deleted {fileName}");
		// On .NET, Windows races between the failing pending read (disabled) and the failing next read (enabled).
		await ThatTheWatchedDirectoryRemovalIsReported(fileSystemWatcher, recorder, fullPath,
			Test.IsNetFramework ? true : null);
	}

	[Test]
	[AutoArguments]
	public async Task DeleteWatchedDirectory_ThenRecreate_ShouldOnlyBeSeenAgainOnMac(string path,
		string fileName)
	{
		FileSystem.Initialize().WithSubdirectory(path);
		string fullPath = FileSystem.Path.GetFullPath(path);
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(fullPath);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.Delete(fullPath);
		_ = recorder.Error.Wait(ExpectTimeout, CancellationToken);

		FileSystem.Directory.CreateDirectory(fullPath);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(fullPath, fileName), "foo");

#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
		bool isSeenAgain = false;
#else
		bool isSeenAgain = Test.RunsOnMac;
#endif
		if (isSeenAgain)
		{
			await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue()
				.Because("FSEvents watches the path, not the directory");
		}
		else
		{
			await That(recorder.Created.Wait(ExpectTimeout, CancellationToken)).IsFalse()
				.Because("the watcher lost the deleted directory");
		}
	}

	[Test]
	[Arguments(1)]
	[Arguments(2)]
	[Arguments(3)]
	public async Task MoveWatchedDirectory_ShouldFollowTheLastLocationOnWindowsAndLinux(int moves)
	{
		FileSystem.Initialize().WithSubdirectory("watched");
		string watched = FileSystem.Path.GetFullPath("watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;
		string current = MoveRepeatedly(watched, moves);

		FileSystem.File.WriteAllText(FileSystem.Path.Combine(current, "a.txt"), "foo");

		if (FollowsMovedDirectory())
		{
			await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue();
			await That(recorder.LastCreatedFullPath).IsEqualTo(FileSystem.Path.Combine(watched, "a.txt"))
				.Because("the watcher reports changes in the moved directory under its unchanged path");
		}
		else
		{
			await That(recorder.Created.Wait(ExpectTimeout, CancellationToken)).IsFalse();
		}

		await That(fileSystemWatcher.Path).IsEqualTo(watched);
	}

	[Test]
	public async Task MoveWatchedDirectory_ThenRecreateOldPath_ShouldOnlyBeSeenOnMacBeforeNet11()
	{
		FileSystem.Initialize().WithSubdirectory("watched");
		string watched = FileSystem.Path.GetFullPath("watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;
		_ = MoveRepeatedly(watched, 1);
		_ = recorder.Error.Wait(ExpectTimeout, CancellationToken);

		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "b.txt"), "foo");

#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
		bool isSeen = false;
#else
		bool isSeen = Test.RunsOnMac;
#endif
		if (isSeen)
		{
			await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue()
				.Because("FSEvents watches the path, not the directory");
		}
		else
		{
			await That(recorder.Created.Wait(ExpectTimeout, CancellationToken)).IsFalse();
		}
	}

	[Test]
	[Arguments(1)]
	[Arguments(2)]
	public async Task MoveWatchedDirectory_ThenRestart_ShouldStartAgainOnPath(int moves)
	{
		FileSystem.Initialize().WithSubdirectory("watched");
		string watched = FileSystem.Path.GetFullPath("watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;
		string current = MoveRepeatedly(watched, moves);
		_ = recorder.Error.Wait(ExpectTimeout, CancellationToken);

		fileSystemWatcher.EnableRaisingEvents = false;
		Exception? exception = Record.Exception(() => fileSystemWatcher.EnableRaisingEvents = true);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(current, "a.txt"), "foo");

		await That(exception != null || recorder.Error.Wait(ExpectSuccess, CancellationToken)).IsTrue()
			.Because("the watcher fails to start, because its path no longer exists");
		await That(recorder.Created.Wait(ExpectTimeout, CancellationToken)).IsFalse()
			.Because("the restart drops the moved directory");

		FileSystem.Directory.CreateDirectory(watched);
		fileSystemWatcher.EnableRaisingEvents = false;
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "b.txt"), "foo");

		await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue()
			.Because("the watcher starts again on its recreated path");
		await That(recorder.LastCreatedFullPath).IsEqualTo(FileSystem.Path.Combine(watched, "b.txt"));
	}

	[Test]
	public async Task MoveWatchedDirectory_WhileEventsAreQueued_ShouldReportAllUnderPath()
	{
		Skip.IfNot(FollowsMovedDirectory());

		FileSystem.Initialize().WithSubdirectory("watched");
		string watched = FileSystem.Path.GetFullPath("watched");
		using ManualResetEventSlim isBlocked = new();
		using ManualResetEventSlim release = new();
		using CountdownEvent created = new(2);
		List<string> fullPaths = [];
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.Created += (_, e) =>
		{
			lock (fullPaths)
			{
				fullPaths.Add(e.FullPath);
			}

			try
			{
				isBlocked.Set();
				release.Wait(ExpectSuccess, CancellationToken);
				created.Signal();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "before.txt"), "foo");
		await That(isBlocked.Wait(ExpectSuccess, CancellationToken)).IsTrue();

		string current = MoveRepeatedly(watched, 1);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(current, "after.txt"), "foo");
		release.Set();

		await That(created.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(fullPaths).IsEqualTo([
			FileSystem.Path.Combine(watched, "before.txt"),
			FileSystem.Path.Combine(watched, "after.txt"),
		]).Because("the watcher reports every change relative to its unchanged path, also after the move");
	}

	[Test]
	[Arguments(1)]
	[Arguments(2)]
	public async Task RenameParentOfWatchedDirectory_ShouldReactLikeThePlatform(int levelsUp)
	{
		Skip.If(Test.RunsOnWindows,
			"Windows denies renaming a parent of a watched directory, which the mock does not simulate");
#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
		Skip.If(Test.RunsOnLinux && FileSystem is MockFileSystem,
			"The mock reports a Renamed event for each moved child before the parent, so on .NET 11 the watcher " +
			"takes the parent rename for a move of the watched directory itself and stops");
#endif

		FileSystem.Initialize();
		string watched = FileSystem.Path.GetFullPath(FileSystem.Path.Combine("grandparent", "parent", "watched"));
		FileSystem.Directory.CreateDirectory(watched);
		string renamed = FileSystem.Path.GetFullPath(levelsUp == 1
			? FileSystem.Path.Combine("grandparent", "parent")
			: "grandparent");
		string movedWatched = levelsUp == 1
			? FileSystem.Path.Combine(renamed + "_renamed", "watched")
			: FileSystem.Path.Combine(renamed + "_renamed", "parent", "watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Move(renamed, renamed + "_renamed");
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(movedWatched, "a.txt"), "foo");

		if (Test.RunsOnLinux)
		{
			await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue()
				.Because("Linux follows the moved directory, also since .NET 11");
			await That(recorder.LastCreatedFullPath).IsEqualTo(FileSystem.Path.Combine(watched, "a.txt"));
			recorder.Created.Reset();
		}
		else
		{
#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
			await That(recorder.Error.Wait(ExpectSuccess, CancellationToken)).IsTrue();
			await That(recorder.Exception).IsExactly<DirectoryNotFoundException>();
#endif
			await That(recorder.Created.Wait(ExpectTimeout, CancellationToken)).IsFalse();
		}

		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "b.txt"), "foo");

#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
		bool isRecreatedSeen = false;
#else
		bool isRecreatedSeen = Test.RunsOnMac;
#endif
		if (isRecreatedSeen)
		{
			await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue()
				.Because("FSEvents watches the path, not the directory");
		}
		else
		{
			await That(recorder.Created.Wait(ExpectTimeout, CancellationToken)).IsFalse();
		}
	}

	private bool FollowsMovedDirectory()
	{
#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
		return Test.RunsOnWindows;
#else
		return !Test.RunsOnMac;
#endif
	}

	private string MoveRepeatedly(string watched, int moves)
	{
		string current = watched;
		for (int i = 1; i <= moves; i++)
		{
			string next = FileSystem.Path.GetFullPath($"location{i}");
			FileSystem.Directory.Move(current, next);
			current = next;
		}

		return current;
	}

	private async Task ThatTheWatchedDirectoryRemovalIsReported(IFileSystemWatcher fileSystemWatcher,
		EventRecorder recorder, string fullPath, bool? isDisabledOnWindows)
	{
		if (Test.RunsOnWindows)
		{
			await That(recorder.Error.Wait(ExpectSuccess, CancellationToken)).IsTrue();
			await That(recorder.Exception).IsExactly<Win32Exception>();
			await That(((Win32Exception)recorder.Exception!).NativeErrorCode).IsEqualTo(5);
			await That(recorder.Exception!.Message)
				.IsEqualTo(Test.IsNetFramework ? "Access is denied" : "Access is denied.");
			if (isDisabledOnWindows != null)
			{
				await That(fileSystemWatcher.EnableRaisingEvents).IsEqualTo(!isDisabledOnWindows.Value);
			}

			return;
		}

#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
		await That(recorder.Error.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(recorder.Exception).IsExactly<DirectoryNotFoundException>();
		await That(recorder.Exception!.HResult).IsEqualTo(-2147024893);
		if (Test.RunsOnMac)
		{
			await That(recorder.Exception.Message)
				.StartsWith("The directory being watched '").And
				.EndsWith($"{FileSystem.Path.GetFileName(fullPath)}/' was deleted or moved.")
				.Because("macOS reports the resolved path with a trailing separator");
		}
		else
		{
			await That(recorder.Exception.Message)
				.IsEqualTo($"The directory being watched '{fullPath}' was deleted or moved.");
		}
#else
		await That(recorder.Error.Wait(ExpectTimeout, CancellationToken)).IsFalse()
			.Because("before .NET 11 Linux and macOS do not report the removed directory");
#endif
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	private sealed class EventRecorder : IDisposable
	{
		private readonly List<string> _changes = [];

		public EventRecorder(IFileSystemWatcher fileSystemWatcher)
		{
			fileSystemWatcher.Created += (_, e) =>
			{
				Add($"Created {e.Name}");
				LastCreatedFullPath = e.FullPath;
				SetIgnoringDisposed(Created);
			};
			fileSystemWatcher.Deleted += (_, e) =>
			{
				Add($"Deleted {e.Name}");
				SetIgnoringDisposed(Deleted);
			};
			fileSystemWatcher.Changed += (_, e) => Add($"Changed {e.Name}");
			fileSystemWatcher.Renamed += (_, e) => Add($"Renamed {e.OldName} -> {e.Name}");
			fileSystemWatcher.Error += (_, e) =>
			{
				Exception = e.GetException();
				SetIgnoringDisposed(Error);
			};
		}

		public string[] Changes
		{
			get
			{
				lock (_changes)
				{
					return _changes.ToArray();
				}
			}
		}

		public ManualResetEventSlim Created { get; } = new();
		public ManualResetEventSlim Deleted { get; } = new();
		public ManualResetEventSlim Error { get; } = new();
		public Exception? Exception { get; private set; }
		public string? LastCreatedFullPath { get; private set; }

		public void Dispose()
		{
			Created.Dispose();
			Deleted.Dispose();
			Error.Dispose();
		}

		private void Add(string change)
		{
			lock (_changes)
			{
				_changes.Add(change);
			}
		}

		private static void SetIgnoringDisposed(ManualResetEventSlim ms)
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
}
