using System.Collections.Concurrent;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class MovedOutDirectoryTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	private const string Marker = "marker.txt";
	private const string Watched = "watched";

	private bool KeepsWatchOnMovedOutDirectory
#if FEATURE_FILESYSTEMWATCHER_LINUX_ENDS_WATCH_OF_MOVED_OUT_DIRECTORY
		=> false;
#else
		=> Test.RunsOnLinux;
#endif

	[Test]
	public async Task MoveNestedSubdirectoryOut_ShouldReportItsChangesOnLinuxBeforeNet11()
	{
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);
		FileSystem.Initialize().WithSubdirectories(FileSystem.Path.Combine(Watched, "a", "b"), "outside");
		using Recorder recorder = StartWatching();

		FileSystem.Directory.Move(FileSystem.Path.Combine(Watched, "a", "b"), FileSystem.Path.Combine("outside", "b"));
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(Watched, "after.txt"), "foo");

		await ThatChangesInMovedOutDirectoryAreReported(recorder, FileSystem.Path.Combine("outside", "b"),
				FileSystem.Path.Combine("a", "b", "leak.txt"), KeepsWatchOnMovedOutDirectory)
			.ConfigureAwait(false);
	}

	[Test]
	public async Task MoveSubdirectoryOut_WhenAChangeFollows_ShouldNotReportItsChanges()
	{
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);
		FileSystem.Initialize().WithSubdirectories(FileSystem.Path.Combine(Watched, "a"), "outside");
		using Recorder recorder = StartWatching();

		FileSystem.Directory.Move(FileSystem.Path.Combine(Watched, "a"), FileSystem.Path.Combine("outside", "a"));
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(Watched, "after.txt"), "foo");

		await ThatChangesInMovedOutDirectoryAreReported(recorder, FileSystem.Path.Combine("outside", "a"),
				FileSystem.Path.Combine("a", "leak.txt"), false)
			.ConfigureAwait(false);
	}

	[Test]
	public async Task MoveSubdirectoryOut_WhenAChangeInsideFollows_ShouldReportOnlyThatChangeOnLinux()
	{
#if FEATURE_FILESYSTEMWATCHER_LINUX_ENDS_WATCH_OF_MOVED_OUT_DIRECTORY
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac || Test.RunsOnLinux);
#else
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);
#endif
		FileSystem.Initialize().WithSubdirectories(FileSystem.Path.Combine(Watched, "a"), "outside");
		using Recorder recorder = StartWatching();

		FileSystem.File.WriteAllText(FileSystem.Path.Combine(Watched, Recorder.Blocker), "foo");
		await That(recorder.Blocking.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		FileSystem.Directory.Move(FileSystem.Path.Combine(Watched, "a"), FileSystem.Path.Combine("outside", "a"));
		FileSystem.File.WriteAllText(FileSystem.Path.Combine("outside", "a", "inside.txt"), "foo");
		recorder.Release.Set();

		await ThatChangesInMovedOutDirectoryAreReported(recorder, FileSystem.Path.Combine("outside", "a"),
				FileSystem.Path.Combine("a", "leak.txt"), false)
			.ConfigureAwait(false);
		string inside = $"Created {FileSystem.Path.Combine("a", "inside.txt")}";
		if (Test.RunsOnLinux)
		{
			await That(recorder.Changes).Contains(inside)
				.Because("the change inside the moved-out directory reports the move, before the runtime removes the watch");
		}
		else
		{
			await That(recorder.Changes).DoesNotContain(inside);
		}
	}

	[Test]
	public async Task MoveSubdirectoryOut_WhenIdle_ShouldReportItsChangesOnLinuxBeforeNet11()
	{
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);
		FileSystem.Initialize().WithSubdirectories(FileSystem.Path.Combine(Watched, "a"), "outside");
		using Recorder recorder = StartWatching();

		FileSystem.Directory.Move(FileSystem.Path.Combine(Watched, "a"), FileSystem.Path.Combine("outside", "a"));

		await That(recorder.MovedOutReported.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await ThatChangesInMovedOutDirectoryAreReported(recorder, FileSystem.Path.Combine("outside", "a"),
				FileSystem.Path.Combine("a", "leak.txt"), KeepsWatchOnMovedOutDirectory)
			.ConfigureAwait(false);
	}

	[Test]
	[Arguments(false, MovedOutChange.None)]
	[Arguments(true, MovedOutChange.None)]
	[Arguments(false, MovedOutChange.MoveAgain)]
	[Arguments(true, MovedOutChange.MoveAgain)]
	[Arguments(false, MovedOutChange.DeleteAndRecreate)]
	public async Task MoveSubdirectoryOut_WithoutDirectoryNameFilter_ShouldReportItsChangesOnLinuxBeforeNet11(
		bool isNested, MovedOutChange change)
	{
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);
		string sub = isNested ? FileSystem.Path.Combine("a", "sub") : "sub";
		FileSystem.Initialize().WithSubdirectories(FileSystem.Path.Combine(Watched, sub), "outside");
		using Recorder recorder = StartWatching(NotifyFilters.FileName | NotifyFilters.LastWrite);

		string movedOut = FileSystem.Path.Combine("outside", "sub");
		FileSystem.Directory.Move(FileSystem.Path.Combine(Watched, sub), movedOut);
		if (change == MovedOutChange.MoveAgain)
		{
			string movedAgain = FileSystem.Path.Combine("outside", "moved-again");
			FileSystem.Directory.Move(movedOut, movedAgain);
			movedOut = movedAgain;
		}
		else if (change == MovedOutChange.DeleteAndRecreate)
		{
			FileSystem.Directory.Delete(movedOut);
			FileSystem.Directory.CreateDirectory(movedOut);
		}

		const int longerThanLinuxWaitsForTheMoveTarget = 100;
		await Task.Delay(longerThanLinuxWaitsForTheMoveTarget, CancellationToken);
		await ThatChangesInMovedOutDirectoryAreReported(recorder, movedOut,
				FileSystem.Path.Combine(sub, "leak.txt"),
				KeepsWatchOnMovedOutDirectory && change != MovedOutChange.DeleteAndRecreate)
			.ConfigureAwait(false);
	}

	public enum MovedOutChange
	{
		None,
		MoveAgain,
		DeleteAndRecreate,
	}

	private Recorder StartWatching(NotifyFilters? notifyFilter = null)
	{
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(FileSystem.Path.GetFullPath(Watched));
		fileSystemWatcher.IncludeSubdirectories = true;
		if (notifyFilter != null)
		{
			fileSystemWatcher.NotifyFilter = notifyFilter.Value;
		}

		Recorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;
		return recorder;
	}

	private async Task ThatChangesInMovedOutDirectoryAreReported(Recorder recorder, string movedOutDirectory,
		string reportedName, bool isReported)
	{
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(movedOutDirectory, "leak.txt"), "foo");
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(Watched, Marker), "foo");

		await That(recorder.MarkerCreated.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		if (isReported)
		{
			await That(recorder.Changes).Contains($"Created {reportedName}")
				.Because("before .NET 11 Linux keeps the inotify watch of the moved-out directory, also when the NotifyFilter does not report its move, unless a following change reports the move of a direct subdirectory or the directory is deleted");
		}
		else
		{
			await That(recorder.Changes).DoesNotContain($"Created {reportedName}");
		}
	}

	private sealed class Recorder : IDisposable
	{
		private readonly ConcurrentQueue<string> _changes = new();
		private readonly IFileSystemWatcher _fileSystemWatcher;

		public Recorder(IFileSystemWatcher fileSystemWatcher)
		{
			_fileSystemWatcher = fileSystemWatcher;
			fileSystemWatcher.Created += (_, e) =>
			{
				_changes.Enqueue($"Created {e.Name}");
				if (string.Equals(e.Name, Marker, StringComparison.Ordinal))
				{
					SetIgnoringDisposed(MarkerCreated);
				}
				else if (string.Equals(e.Name, Blocker, StringComparison.Ordinal))
				{
					SetIgnoringDisposed(Blocking);
					WaitIgnoringDisposed(Release);
				}
			};
			fileSystemWatcher.Deleted += (_, e) =>
			{
				_changes.Enqueue($"Deleted {e.Name}");
				SetIgnoringDisposed(MovedOutReported);
			};
			fileSystemWatcher.Changed += (_, e) => _changes.Enqueue($"Changed {e.Name}");
			fileSystemWatcher.Renamed += (_, e) => _changes.Enqueue($"Renamed {e.OldName} -> {e.Name}");
		}

		public const string Blocker = "blocker.txt";

		public ManualResetEventSlim Blocking { get; } = new();
		public string[] Changes => [.._changes];
		public ManualResetEventSlim MarkerCreated { get; } = new();
		public ManualResetEventSlim MovedOutReported { get; } = new();
		public ManualResetEventSlim Release { get; } = new();

		public void Dispose()
		{
			Release.Set();
			_fileSystemWatcher.Dispose();
			Blocking.Dispose();
			MarkerCreated.Dispose();
			MovedOutReported.Dispose();
			Release.Dispose();
		}

		private static void WaitIgnoringDisposed(ManualResetEventSlim ms)
		{
			try
			{
				ms.Wait(TimeSpan.FromSeconds(30));
			}
			catch (ObjectDisposedException)
			{
				// The test already finished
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
				// The test already finished
			}
		}
	}
}
