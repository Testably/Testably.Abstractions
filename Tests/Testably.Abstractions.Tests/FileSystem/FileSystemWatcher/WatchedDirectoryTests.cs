using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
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
		using ManualResetEventSlim deleteReturned = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(fullPath);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.Deleted += (_, _) => deleteReturned.Wait(ExpectSuccess, CancellationToken);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(fullPath, true);
		deleteReturned.Set();

		await That(recorder.Deleted.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(recorder.Changes).Contains($"Deleted {fileName}");
		// The real watcher keeps the flag while a handler blocks the next read, which the mock does not model.
		bool isDisabled = FileSystem is MockFileSystem;
		await ThatTheWatchedDirectoryRemovalIsReported(fileSystemWatcher, recorder, fullPath, isDisabled);
	}

	[Test]
	[AutoArguments]
	public async Task DeleteWatchedDirectory_Recursive_WhenHandlersKeepUp_ShouldReportContentAndDisable(string path,
		string fileName)
	{
		Skip.IfNot(Test.RunsOnWindows, "Only Windows disables the watcher when the watched directory is deleted");
		SkipIfBrittleTestsShouldBeSkipped();

		FileSystem.Initialize().WithSubdirectory(path);
		string fullPath = FileSystem.Path.GetFullPath(path);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(fullPath, fileName), "foo");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(fullPath);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(fullPath, true);

		await ThatTheWatchedDirectoryRemovalIsReported(fileSystemWatcher, recorder, fullPath, true);
		await That(recorder.Changes).Contains($"Deleted {fileName}")
			.Because("the content was read before the removal failed the pending read");
	}

	[Test]
	[AutoArguments]
	public async Task DeleteWatchedDirectory_Recursive_ThenRecreateAndEnable_ShouldWatchAgain(string path,
		string fileName, string newFileName)
	{
		Skip.IfNot(Test.RunsOnWindows, "Only Windows disables the watcher when the watched directory is deleted");
		SkipIfBrittleTestsShouldBeSkipped();

		FileSystem.Initialize().WithSubdirectory(path);
		string fullPath = FileSystem.Path.GetFullPath(path);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(fullPath, fileName), "foo");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(fullPath);
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.Delete(fullPath, true);
		await ThatTheWatchedDirectoryRemovalIsReported(fileSystemWatcher, recorder, fullPath, true);

		FileSystem.Directory.CreateDirectory(fullPath);
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(fullPath, newFileName), "foo");

		await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue()
			.Because("enabling the watcher is enough to watch the recreated directory, as the removal disabled it");
		await That(recorder.LastCreatedFullPath).IsEqualTo(FileSystem.Path.Combine(fullPath, newFileName));
	}

	[Test]
	public async Task DeleteWatchedDirectory_RestartFromErrorHandler_ShouldWatchAgain()
	{
#if !FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
		Skip.IfNot(Test.RunsOnWindows, "Before .NET 11 Linux and macOS do not report the removed directory");
#endif

		FileSystem.Initialize().WithSubdirectory("watched").WithSubdirectory("other");
		string watched = FileSystem.Path.GetFullPath("watched");
		string other = FileSystem.Path.GetFullPath("other");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		using EventRecorder recorder = new(fileSystemWatcher);
		using ManualResetEventSlim restarted = new();
		int errorCount = 0;
		fileSystemWatcher.Error += (_, _) =>
		{
			if (Interlocked.Increment(ref errorCount) == 1)
			{
				fileSystemWatcher.EnableRaisingEvents = false;
				fileSystemWatcher.Path = other;
				fileSystemWatcher.EnableRaisingEvents = true;
				EventRecorder.SetIgnoringDisposed(restarted);
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(watched);
		await That(restarted.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(other, "a.txt"), "foo");

		if (Test.IsNetFramework)
		{
			await That(recorder.Created.Wait(EnsureTimeout, CancellationToken)).IsFalse()
				.Because(".NET Framework disables the watcher after the Error event");
			await That(fileSystemWatcher.EnableRaisingEvents).IsFalse();
			return;
		}

		await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue()
			.Because("the watcher keeps the session started in the Error handler");
		await That(recorder.LastCreatedFullPath).IsEqualTo(FileSystem.Path.Combine(other, "a.txt"));
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task DeleteWatchedDirectory_ThenRecreate_ShouldNotReportTheWatchedDirectory(
		bool includeSubdirectories)
	{
		FileSystem.Initialize().WithSubdirectory("watched");
		string watched = FileSystem.Path.GetFullPath("watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.NotifyFilter = AllNotifyFilters;
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.Delete(watched);
		_ = recorder.Error.Wait(ExpectTimeout, CancellationToken);

		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "a.txt"), "foo");
		await Task.Delay(EnsureTimeout, CancellationToken);

		await That(recorder.Changes.Where(c => c is [.., ' '])).IsEmpty()
			.Because("no platform reports the watched directory itself");
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task ChangeWatchedDirectory_ShouldNotBeReported(bool includeSubdirectories)
	{
		FileSystem.Initialize().WithSubdirectory("watched");
		string watched = FileSystem.Path.GetFullPath("watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.NotifyFilter = AllNotifyFilters;
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		if (!Test.IsNetFramework)
		{
			// The watcher on .NET Framework denies setting the timestamps of its directory.
			FileSystem.Directory.SetLastWriteTime(watched, new DateTime(2000, 1, 1));
			FileSystem.Directory.SetCreationTime(watched, new DateTime(2000, 1, 1));
		}

		FileSystem.File.SetAttributes(watched, FileAttributes.Directory | FileAttributes.Hidden);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "a.txt"), "foo");

		await That(recorder.Created.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(recorder.Changes.Where(c => c is [.., ' '])).IsEmpty()
			.Because("no platform reports the watched directory itself");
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

#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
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
			await That(recorder.Created.Wait(EnsureTimeout, CancellationToken)).IsFalse()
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
			await That(recorder.Created.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		}

		await That(fileSystemWatcher.Path).IsEqualTo(watched);
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task MoveWatchedDirectory_WithContent_ShouldNotReportTheContent(bool includeSubdirectories)
	{
		FileSystem.Initialize().WithSubdirectory("watched").Initialized(s => s
			.WithFile("a.txt")
			.WithSubdirectory("sub").Initialized(t => t.WithFile("b.txt")));
		string watched = FileSystem.Path.GetFullPath("watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		_ = MoveRepeatedly(watched, 1);

		await That(recorder.Deleted.Wait(EnsureTimeout, CancellationToken)).IsFalse()
			.Because("the content keeps its place relative to the moved directory");
		// FSEvents on macOS may still report the creation of the content shortly before the watcher started.
		await That(recorder.Changes.Where(c => !c.StartsWith("Created ", StringComparison.Ordinal) && !c.StartsWith("Changed ", StringComparison.Ordinal))).IsEmpty()
			.Because("the content keeps its place relative to the moved directory");
	}

	[Test]
	public async Task MoveSubdirectoryWithContent_ShouldOnlyReportTheSubdirectory()
	{
		FileSystem.Initialize().WithSubdirectory("watched").Initialized(s => s
			.WithSubdirectory("sub").Initialized(t => t.WithFile("a.txt")));
		string watched = FileSystem.Path.GetFullPath("watched");
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.IncludeSubdirectories = true;
		using EventRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.Move(FileSystem.Path.Combine(watched, "sub"),
			FileSystem.Path.Combine(watched, "moved"));

		await That(recorder.Renamed.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await Task.Delay(EnsureTimeout, CancellationToken);
		await That(recorder.Changes).Contains("Renamed sub -> moved");
		// FSEvents on macOS may still report the creation of the content under its old location shortly before the
		// watcher started, but nothing for the content under its new location.
		string movedContent = "moved" + FileSystem.Path.DirectorySeparatorChar;
		await That(recorder.Changes.Where(c => c.Contains(movedContent, StringComparison.Ordinal))).IsEmpty()
			.Because("the content keeps its place relative to the moved directory");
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

#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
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
			await That(recorder.Created.Wait(EnsureTimeout, CancellationToken)).IsFalse();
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
		await That(recorder.Created.Wait(EnsureTimeout, CancellationToken)).IsFalse()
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
		using CountdownEvent created = new(3);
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
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "queued.txt"), "foo");

		string current = MoveRepeatedly(watched, 1);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(current, "after.txt"), "foo");
		release.Set();

		await That(created.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(fullPaths).IsEqualTo([
			FileSystem.Path.Combine(watched, "before.txt"),
			FileSystem.Path.Combine(watched, "queued.txt"),
			FileSystem.Path.Combine(watched, "after.txt"),
		]).Because("the watcher reports every change relative to its unchanged path, also the ones queued before "
		           + "the move and the ones after it");
	}

	[Test]
	[Arguments(1)]
	[Arguments(2)]
	public async Task RenameParentOfWatchedDirectory_ShouldReactLikeThePlatform(int levelsUp)
	{
		Skip.If(Test.RunsOnWindows,
			"Windows denies renaming a parent of a watched directory, which the mock does not simulate");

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
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
			await That(recorder.Error.Wait(ExpectSuccess, CancellationToken)).IsTrue();
			await That(recorder.Exception).IsExactly<DirectoryNotFoundException>();
#endif
			await That(recorder.Created.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		}

		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(watched, "b.txt"), "foo");

#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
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
			await That(recorder.Created.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		}
	}

	private const NotifyFilters AllNotifyFilters = NotifyFilters.Attributes | NotifyFilters.CreationTime
		| NotifyFilters.DirectoryName | NotifyFilters.FileName | NotifyFilters.LastAccess
		| NotifyFilters.LastWrite | NotifyFilters.Security | NotifyFilters.Size;

	private bool FollowsMovedDirectory()
	{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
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
		EventRecorder recorder, string fullPath, bool isDisabledOnWindows)
	{
		if (Test.RunsOnWindows)
		{
			await That(recorder.Error.Wait(ExpectSuccess, CancellationToken)).IsTrue();
			await That(recorder.Exception).IsExactly<Win32Exception>();
			await That(((Win32Exception)recorder.Exception!).NativeErrorCode).IsEqualTo(5);
			if (FileSystem is MockFileSystem)
			{
				await That(recorder.Exception!.Message)
					.IsEqualTo(Test.IsNetFramework ? "Access is denied" : "Access is denied.")
					.Because("the mock reports the English message, while the real one is localized by the operating system");
			}

			if (isDisabledOnWindows)
			{
				await That(SpinWait.SpinUntil(() => !fileSystemWatcher.EnableRaisingEvents, ExpectSuccess)).IsTrue()
					.Because("the removal fails the pending read, which disables the watcher, on the .NET Framework "
					         + "only after the Error handler returned");
			}
			else
			{
				await That(fileSystemWatcher.EnableRaisingEvents).IsTrue()
					.Because("the removal happens while the handlers block the next read, whose start fails without "
					         + "disabling the watcher");
			}

			return;
		}

#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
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
		await That(recorder.Error.Wait(EnsureTimeout, CancellationToken)).IsFalse()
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
			fileSystemWatcher.Renamed += (_, e) =>
			{
				Add($"Renamed {e.OldName} -> {e.Name}");
				SetIgnoringDisposed(Renamed);
			};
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
		public ManualResetEventSlim Renamed { get; } = new();

		public void Dispose()
		{
			Created.Dispose();
			Deleted.Dispose();
			Error.Dispose();
			Renamed.Dispose();
		}

		private void Add(string change)
		{
			lock (_changes)
			{
				_changes.Add(change);
			}
		}

		public static void SetIgnoringDisposed(ManualResetEventSlim ms)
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
