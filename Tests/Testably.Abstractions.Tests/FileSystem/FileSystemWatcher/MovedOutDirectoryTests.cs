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
#if FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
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

	private Recorder StartWatching()
	{
		IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(FileSystem.Path.GetFullPath(Watched));
		fileSystemWatcher.IncludeSubdirectories = true;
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
				.Because("before .NET 11 Linux keeps the inotify watch of the moved-out directory, unless a following change reports the move of a direct subdirectory");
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
			};
			fileSystemWatcher.Deleted += (_, e) =>
			{
				_changes.Enqueue($"Deleted {e.Name}");
				SetIgnoringDisposed(MovedOutReported);
			};
			fileSystemWatcher.Changed += (_, e) => _changes.Enqueue($"Changed {e.Name}");
			fileSystemWatcher.Renamed += (_, e) => _changes.Enqueue($"Renamed {e.OldName} -> {e.Name}");
		}

		public string[] Changes => [.._changes];
		public ManualResetEventSlim MarkerCreated { get; } = new();
		public ManualResetEventSlim MovedOutReported { get; } = new();

		public void Dispose()
		{
			_fileSystemWatcher.Dispose();
			MarkerCreated.Dispose();
			MovedOutReported.Dispose();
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
