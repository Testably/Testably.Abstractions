#if FEATURE_FILESYSTEM_LINK
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class SymbolicLinkEventsTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task DeleteDirectorySymbolicLink_ShouldKeepWatchingTheTarget(
		string target, string link, string fileName)
		=> await ThatRemovingTheLinkKeepsWatchingTheTarget(target, link, fileName,
			() => FileSystem.Directory.Delete(link));

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_DirectorySymbolicLinkToFile_ShouldFailLikeThePlatform(
		string target, string link)
	{
		FileSystem.File.WriteAllText(target, null);
		FileSystem.Directory.CreateSymbolicLink(link, target);

		await ThatTheWatcherOfTheLinkFails(link);
	}

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_DirectorySymbolicLinkToItself_ShouldFailLikeThePlatform(
		string link)
	{
		FileSystem.Directory.CreateSymbolicLink(link, link);

		await ThatTheWatcherOfTheLinkFails(link);
	}

	[Test]
	[Arguments(WatcherChangeTypes.Created)]
	[Arguments(WatcherChangeTypes.Changed)]
	[Arguments(WatcherChangeTypes.Deleted)]
	[Arguments(WatcherChangeTypes.Renamed)]
	public async Task Events_OfDirectorySymbolicLink_ShouldReportThePathOfTheLink(
		WatcherChangeTypes changeType)
	{
		const string target = "target";
		const string link = "link";
		const string existing = "existing.txt";
		FileSystem.Directory.CreateDirectory(target);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(target, existing), "foo");
		FileSystem.Directory.CreateSymbolicLink(link, target);
		List<(WatcherChangeTypes ChangeType, string FullPath)> events = [];
		FileSystemEventHandler handler = (_, eventArgs) =>
		{
			lock (events)
			{
				events.Add((eventArgs.ChangeType, eventArgs.FullPath));
			}
		};
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(link);
		sut.Created += handler;
		sut.Changed += handler;
		sut.Deleted += handler;
		sut.Renamed += (_, eventArgs) => handler(null!, eventArgs);
		sut.EnableRaisingEvents = true;

		string expectedName;
		switch (changeType)
		{
			case WatcherChangeTypes.Created:
				expectedName = "new.txt";
				FileSystem.File.WriteAllText(FileSystem.Path.Combine(target, expectedName), "foo");
				break;
			case WatcherChangeTypes.Changed:
				expectedName = existing;
				FileSystem.File.AppendAllText(FileSystem.Path.Combine(target, expectedName), "bar");
				break;
			case WatcherChangeTypes.Deleted:
				expectedName = existing;
				FileSystem.File.Delete(FileSystem.Path.Combine(target, expectedName));
				break;
			default:
				expectedName = "moved.txt";
				FileSystem.File.Move(FileSystem.Path.Combine(target, existing),
					FileSystem.Path.Combine(target, expectedName));
				break;
		}

		string expectedFullPath = FileSystem.Path.Combine(link, expectedName);
		bool found = false;
		DateTime end = DateTime.UtcNow.AddMilliseconds(ExpectSuccess);
		while (!found && DateTime.UtcNow < end)
		{
			lock (events)
			{
				found = events.Contains((changeType, expectedFullPath));
			}

			if (!found)
			{
				await Task.Delay(10, CancellationToken);
			}
		}

		await That(found).IsTrue()
			.Because($"the {changeType} event must report the path below the link");
	}

	[Test]
	[AutoArguments]
	public async Task Events_OfChangeThroughDirectorySymbolicLink_ShouldBeReportedForTheTarget(
		string target, string link, string fileName)
	{
		FileSystem.Directory.CreateDirectory(target);
		FileSystem.Directory.CreateSymbolicLink(link, target);
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(target);
		using FileSystemWatcherRecorder recorder = new(sut);
		sut.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(FileSystem.Path.Combine(link, fileName), "foo");

		bool created = await recorder.WaitUntil(
			events => events.Contains((WatcherChangeTypes.Created, fileName)),
			ExpectSuccess, CancellationToken);
		await That(created).IsTrue()
			.Because("the file is created in the target directory");
	}

	[Test]
	[AutoArguments]
	public async Task Events_OfSubdirectoryBelowDirectorySymbolicLink_ShouldBeReported(
		string target, string link, string subdirectory, string fileName)
	{
		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(target, subdirectory));
		FileSystem.Directory.CreateSymbolicLink(link, target);
		using IFileSystemWatcher sut =
			FileSystem.FileSystemWatcher.New(FileSystem.Path.Combine(link, subdirectory));
		using FileSystemWatcherRecorder recorder = new(sut);
		sut.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(FileSystem.Path.Combine(target, subdirectory, fileName), "foo");

		bool created = await recorder.WaitUntil(
			events => events.Contains((WatcherChangeTypes.Created, fileName)),
			ExpectSuccess, CancellationToken);
		await That(created).IsTrue()
			.Because("the watched path resolves to the subdirectory of the target");
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task IncludeSubdirectories_DirectorySymbolicLink_ShouldReportNestedChangesOnlyWhenEnabled(
		bool includeSubdirectories)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		const string target = "target";
		const string link = "link";
		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(target, "sub"));
		FileSystem.Directory.CreateSymbolicLink(link, target);
		string nestedName = FileSystem.Path.Combine("sub", "deep");
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(link);
		sut.NotifyFilter = NotifyFilters.DirectoryName;
		sut.IncludeSubdirectories = includeSubdirectories;
		using FileSystemWatcherRecorder recorder = new(sut);
		sut.EnableRaisingEvents = true;

		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(target, nestedName));

		bool result = await recorder.WaitUntil(
			events => events.Contains((WatcherChangeTypes.Created, nestedName)),
			includeSubdirectories ? ExpectSuccess : EnsureTimeout, CancellationToken);
		await That(result).IsEqualTo(includeSubdirectories);
	}

	[Test]
	public async Task IncludeSubdirectories_RenameInSubdirectoryOfDirectorySymbolicLink_ShouldReportThePathOfTheLink()
	{
		const string target = "target";
		const string link = "link";
		string subdirectory = FileSystem.Path.Combine(target, "sub");
		FileSystem.Directory.CreateDirectory(subdirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(subdirectory, "old.txt"), "foo");
		FileSystem.Directory.CreateSymbolicLink(link, target);
		RenamedEventArgs? renamed = null;
		using ManualResetEventSlim renamedReported = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(link);
		sut.IncludeSubdirectories = true;
		sut.Renamed += (_, e) =>
		{
			renamed = e;
			try
			{
				renamedReported.Set();
			}
			catch (ObjectDisposedException)
			{
				// The test already finished
			}
		};
		sut.EnableRaisingEvents = true;

		FileSystem.File.Move(FileSystem.Path.Combine(subdirectory, "old.txt"),
			FileSystem.Path.Combine(subdirectory, "new.txt"));

		await That(renamedReported.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(renamed!.OldFullPath).IsEqualTo(FileSystem.Path.Combine(link, "sub", "old.txt"));
		await That(renamed.FullPath).IsEqualTo(FileSystem.Path.Combine(link, "sub", "new.txt"));
	}

	[Test]
	[AutoArguments]
	public async Task MoveDirectorySymbolicLink_ShouldKeepWatchingTheTarget(
		string target, string link, string destination, string fileName)
		=> await ThatRemovingTheLinkKeepsWatchingTheTarget(target, link, fileName,
			() => FileSystem.Directory.Move(link, destination));

	[Test]
	[AutoArguments]
	public async Task MoveParentOfDirectorySymbolicLink_ShouldKeepWatchingTheTarget(
		string target, string parent, string link, string destination, string fileName)
	{
		FileSystem.Directory.CreateDirectory(parent);

		await ThatRemovingTheLinkKeepsWatchingTheTarget(
			FileSystem.Path.GetFullPath(target), FileSystem.Path.Combine(parent, link), fileName,
			() => FileSystem.Directory.Move(parent, destination));
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task MoveParentOfDirectorySymbolicLinkTarget_ShouldReactLikeThePlatform(bool isLinkMovedAlong)
	{
		Skip.If(Test.RunsOnWindows,
			"Windows denies renaming a parent of a watched directory, which the mock does not simulate");

		string target = FileSystem.Path.Combine("parent", "target");
		FileSystem.Directory.CreateDirectory(target);
		string link = isLinkMovedAlong ? FileSystem.Path.Combine("parent", "link") : "link";
		FileSystem.Directory.CreateSymbolicLink(link, isLinkMovedAlong ? "target" : target);
		using ManualResetEventSlim errorRaised = new();
		Exception? error = null;
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(link);
		using FileSystemWatcherRecorder recorder = new(sut);
		sut.Error += (_, e) =>
		{
			error = e.GetException();
			errorRaised.Set();
		};
		sut.EnableRaisingEvents = true;

		FileSystem.Directory.Move("parent", "moved");
		FileSystem.File.WriteAllText(FileSystem.Path.Combine("moved", "target", "a.txt"), "foo");

		if (Test.RunsOnLinux)
		{
			bool created = await recorder.WaitUntil(
				events => events.Contains((WatcherChangeTypes.Created, "a.txt")),
				ExpectSuccess, CancellationToken);
			await That(created).IsTrue()
				.Because("Linux holds the inode of the target, which moves along, also since .NET 11");
			await That(error).IsNull();
		}
		else
		{
#if FEATURE_FILESYSTEMWATCHER_NET11_BEHAVIOR
			await That(errorRaised.Wait(ExpectSuccess, CancellationToken)).IsTrue()
				.Because("FSEvents reports the move of a parent of the resolved target path as a removal");
			await That(error).IsExactly<DirectoryNotFoundException>();
#endif
			bool created = await recorder.WaitUntil(
				events => events.Contains((WatcherChangeTypes.Created, "a.txt")),
				EnsureTimeout, CancellationToken);
			await That(created).IsFalse()
				.Because("macOS watches the path of the target, which the move left");
		}
	}

	private async Task ThatRemovingTheLinkKeepsWatchingTheTarget(
		string target, string link, string fileName, Action removeLink)
	{
		FileSystem.Directory.CreateDirectory(target);
		FileSystem.Directory.CreateSymbolicLink(link, target);
		Exception? error = null;
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(link);
		using FileSystemWatcherRecorder recorder = new(sut);
		sut.Error += (_, e) => error = e.GetException();
		sut.EnableRaisingEvents = true;

		removeLink();
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(target, fileName), "foo");

		bool created = await recorder.WaitUntil(
			events => events.Contains((WatcherChangeTypes.Created, fileName)),
			ExpectSuccess, CancellationToken);
		await That(created).IsTrue().Because("the watcher holds the target, not the link");
		await That(error).IsNull().Because("only the link was removed, not the watched directory");
		await That(sut.EnableRaisingEvents).IsTrue();
	}

	private async Task ThatTheWatcherOfTheLinkFails(string link)
	{
		if (Test.RunsOnWindows)
		{
			using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(link);

			void Enable()
			{
				sut.EnableRaisingEvents = true;
			}

			await That(Enable).Throws<FileNotFoundException>();
		}
		else
		{
			void Create()
			{
				_ = FileSystem.FileSystemWatcher.New(link);
			}

			await That(Create).Throws<ArgumentException>().WithHResult(-2147024809);
		}
	}
}
#endif
