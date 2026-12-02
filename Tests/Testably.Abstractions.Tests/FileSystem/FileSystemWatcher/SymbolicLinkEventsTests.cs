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
