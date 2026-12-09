// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

public partial class MoveTests
{
	[Test]
	[Arguments(true, "nested")]
	[Arguments(false, "nested")]
	[Arguments(true, "nested", "deep")]
	[Arguments(false, "nested", "deep")]
	public async Task Unix_MoveOutsideToNested_ShouldInvokeNothingOrCreated(
		bool includeSubdirectories,
		params string[] paths
	)
	{
		Skip.If(Test.RunsOnWindows);
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);

		// Arrange

		// short names, otherwise the path will be too long
		const string outsideDirectory = "outside";
		const string insideDirectory = "inside";
		const string targetName = "target";

		string nestedDirectory = FileSystem.Path.Combine(paths);

		string expectedName = FileSystem.Path.Combine(nestedDirectory, targetName);

		string insideSubDirectory = FileSystem.Path.Combine(insideDirectory, nestedDirectory);

		string outsideTarget = FileSystem.Path.Combine(outsideDirectory, targetName);
		string insideTarget = FileSystem.Path.Combine(insideSubDirectory, targetName);

		FileSystem.Initialize().WithSubdirectories(insideSubDirectory, outsideTarget);

		using IFileSystemWatcher fileSystemWatcher
			= FileSystem.FileSystemWatcher.New(insideDirectory);

		using ManualResetEventSlim createdMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Created,
			out ConcurrentBag<FileSystemEventArgs> createdBag
		);

		using ManualResetEventSlim deletedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Deleted
		);

		using ManualResetEventSlim changedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Changed
		);

		using ManualResetEventSlim renamedMs = AddRenamedEventHandler(fileSystemWatcher);

		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		// Act

		FileSystem.Directory.Move(outsideTarget, insideTarget);

		// Assert

		await That(createdMs.Wait(includeSubdirectories ? ExpectSuccess : ExpectTimeout, CancellationToken))
			.IsEqualTo(includeSubdirectories);

		await That(deletedMs.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(changedMs.Wait(ExpectTimeout, CancellationToken)).IsFalse();
		await That(renamedMs.Wait(ExpectTimeout, CancellationToken)).IsFalse();

		await ThatIsSingleOrEmpty(createdBag, !includeSubdirectories);

		if (includeSubdirectories)
		{
			await That(createdBag.TryTake(out FileSystemEventArgs? createdEvent)).IsTrue();

			await That(createdEvent!)
				.Whose(x => x.ChangeType, it => it.IsEqualTo(WatcherChangeTypes.Created))
				.And
				.Whose(x => x.Name, it => it.IsEqualTo(expectedName))
				.And
				.Whose(x => x.FullPath, it => it.IsEqualTo(insideTarget));
		}
	}

	[Test]
	[Arguments(true, "nested")]
	[Arguments(false, "nested")]
	[Arguments(true, "nested", "deep")]
	[Arguments(false, "nested", "deep")]
	public async Task Unix_MoveInsideToNested_ShouldInvokeDeletedOrRenamed(
		bool includeSubdirectories,
		params string[] paths
	)
	{
		Skip.If(Test.RunsOnWindows);
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);

		// Arrange

		// When moving items from inside to nested on Mac when IncludeSubdirectories is false, then it will invoke a Renamed rather than Deleted
		bool isRenamed = Test.RunsOnMac || includeSubdirectories;

		// short names, otherwise the path will be too long
		const string insideDirectory = "inside";
		const string targetName = "target";

		string nestedDirectory = FileSystem.Path.Combine(paths);

		string expectedName = FileSystem.Path.Combine(nestedDirectory, targetName);

		string insideSubDirectory = FileSystem.Path.Combine(insideDirectory, nestedDirectory);

		string insideTarget = FileSystem.Path.Combine(insideDirectory, targetName);
		string nestedTarget = FileSystem.Path.Combine(insideSubDirectory, targetName);

		FileSystem.Initialize().WithSubdirectories(insideSubDirectory, insideTarget);

		using IFileSystemWatcher fileSystemWatcher
			= FileSystem.FileSystemWatcher.New(insideDirectory);

		using ManualResetEventSlim deletedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Deleted,
			out ConcurrentBag<FileSystemEventArgs> deletedBag
		);

		using ManualResetEventSlim renamedMs = AddRenamedEventHandler(
			fileSystemWatcher, out ConcurrentBag<RenamedEventArgs> renamedBag
		);

		using ManualResetEventSlim createdMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Created
		);

		using ManualResetEventSlim changedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Changed
		);

		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		// Act

		FileSystem.Directory.Move(insideTarget, nestedTarget);

		// Assert

		await That(deletedMs.Wait(!isRenamed ? ExpectSuccess : ExpectTimeout, CancellationToken))
			.IsEqualTo(!isRenamed);

		await That(renamedMs.Wait(isRenamed ? ExpectSuccess : ExpectTimeout, CancellationToken))
			.IsEqualTo(isRenamed);

		await That(changedMs.Wait(EnsureTimeout, CancellationToken)).IsFalse();

		await That(createdMs.Wait(ExpectTimeout, CancellationToken)).IsFalse();

		await ThatIsSingleOrEmpty(deletedBag, isRenamed);
		await ThatIsSingleOrEmpty(renamedBag, !isRenamed);

		if (isRenamed)
		{
			await That(renamedBag.TryTake(out RenamedEventArgs? renamedEvent)).IsTrue();

			await That(renamedEvent!)
				.Whose(x => x.Name, it => it.IsEqualTo(expectedName))
				.And
				.Whose(x => x.FullPath, it => it.IsEqualTo(nestedTarget))
				.And
				.Whose(x => x.OldName, it => it.IsEqualTo(targetName))
				.And
				.Whose(x => x.OldFullPath, it => it.IsEqualTo(insideTarget));
		}
		else
		{
			await That(deletedBag.TryTake(out FileSystemEventArgs? createdEvent)).IsTrue();

			await That(createdEvent!)
				.Whose(x => x.ChangeType, it => it.IsEqualTo(WatcherChangeTypes.Deleted))
				.And
				.Whose(x => x.Name, it => it.IsEqualTo(targetName))
				.And
				.Whose(x => x.FullPath, it => it.IsEqualTo(insideTarget));
		}
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	[Arguments(true, "deep")]
	[Arguments(false, "deep")]
	public async Task Unix_MoveNestedTo_ShouldInvokeCreatedOrRenamed(
		bool includeSubdirectories,
		string? path = null
	)
	{
		Skip.If(Test.RunsOnWindows);
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);

		// Arrange

		bool isCreated = !includeSubdirectories && path is null;

		// short names, otherwise the path will be too long
		const string insideDirectory = "inside";
		const string targetName = "target";
		const string nestedDirName = "nested";

		string expectedOldName = FileSystem.Path.Combine(nestedDirName, targetName);

		string expectedName = path is null
			? targetName
			: FileSystem.Path.Combine(nestedDirName, path, targetName);

		string nestedDirectory = FileSystem.Path.Combine(insideDirectory, nestedDirName);

		string targetDir = path is null
			? insideDirectory
			: FileSystem.Path.Combine(nestedDirectory, path);

		string target = FileSystem.Path.Combine(targetDir, targetName);

		string source = FileSystem.Path.Combine(nestedDirectory, targetName);

		FileSystem.Initialize().WithSubdirectories(targetDir, source);

		using IFileSystemWatcher fileSystemWatcher
			= FileSystem.FileSystemWatcher.New(insideDirectory);

		using ManualResetEventSlim renamedMs = AddRenamedEventHandler(
			fileSystemWatcher, out ConcurrentBag<RenamedEventArgs> renamedBag
		);

		using ManualResetEventSlim createdMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Created,
			out ConcurrentBag<FileSystemEventArgs> createdBag
		);

		using ManualResetEventSlim changedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Changed
		);

		using ManualResetEventSlim deletedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Deleted
		);

		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		// Act

		FileSystem.Directory.Move(source, target);

		// Assert

		await That(createdMs.Wait(isCreated ? ExpectSuccess : ExpectTimeout, CancellationToken))
			.IsEqualTo(isCreated);

		await That(renamedMs.Wait(includeSubdirectories ? ExpectSuccess : ExpectTimeout, CancellationToken))
			.IsEqualTo(includeSubdirectories);

		await That(changedMs.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(deletedMs.Wait(ExpectTimeout, CancellationToken)).IsFalse();

		await ThatIsSingleOrEmpty(createdBag, !isCreated);

		if (isCreated)
		{
			await That(createdBag.TryTake(out FileSystemEventArgs? createdEvent)).IsTrue();

			await That(createdEvent!)
				.Whose(x => x.ChangeType, it => it.IsEqualTo(WatcherChangeTypes.Created))
				.And
				.Whose(x => x.Name, it => it.IsEqualTo(expectedName))
				.And
				.Whose(x => x.FullPath, it => it.IsEqualTo(target));
		}

		await ThatIsSingleOrEmpty(renamedBag, !includeSubdirectories);

		if (includeSubdirectories)
		{
			await That(renamedBag.TryTake(out RenamedEventArgs? renamedEvent)).IsTrue();

			await That(renamedEvent!)
				.Whose(x => x.Name, it => it.IsEqualTo(expectedName))
				.And
				.Whose(x => x.FullPath, it => it.IsEqualTo(target))
				.And
				.Whose(x => x.OldName, it => it.IsEqualTo(expectedOldName))
				.And
				.Whose(x => x.OldFullPath, it => it.IsEqualTo(source));
		}
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	[Arguments(true, "nested")]
	[Arguments(false, "nested")]
	public async Task Unix_MoveNestedFromTwoLevelsTo_ShouldInvokeRenamedOrCreated(
		bool includeSubdirectories,
		string? path = null
	)
	{
		Skip.If(Test.RunsOnWindows);
		SkipIfBrittleTestsShouldBeSkipped(Test.RunsOnMac);

		// Arrange

		bool isCreated = !includeSubdirectories && path is null;

		// short names, otherwise the path will be too long
		const string insideDirectory = "inside";
		const string targetName = "target";

		string deepNestedDirectory = FileSystem.Path.Combine("nested", "deep");

		string expectedOldName = FileSystem.Path.Combine(deepNestedDirectory, targetName);
		string expectedName = path is null ? targetName : FileSystem.Path.Combine(path, targetName);

		string targetDir = path is null
			? insideDirectory
			: FileSystem.Path.Combine(insideDirectory, path);

		string target = FileSystem.Path.Combine(targetDir, targetName);

		string source = FileSystem.Path.Combine(insideDirectory, deepNestedDirectory, targetName);

		FileSystem.Initialize().WithSubdirectories(targetDir, source);

		using IFileSystemWatcher fileSystemWatcher
			= FileSystem.FileSystemWatcher.New(insideDirectory);

		using ManualResetEventSlim renamedMs = AddRenamedEventHandler(
			fileSystemWatcher, out ConcurrentBag<RenamedEventArgs> renamedBag
		);

		using ManualResetEventSlim createdMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Created,
			out ConcurrentBag<FileSystemEventArgs> createdBag
		);

		using ManualResetEventSlim changedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Changed
		);

		using ManualResetEventSlim deletedMs = AddEventHandler(
			fileSystemWatcher, WatcherChangeTypes.Deleted
		);

		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;
		fileSystemWatcher.EnableRaisingEvents = true;

		// Act

		FileSystem.Directory.Move(source, target);

		// Assert

		await That(createdMs.Wait(isCreated ? ExpectSuccess : ExpectTimeout, CancellationToken))
			.IsEqualTo(isCreated);

		await That(renamedMs.Wait(includeSubdirectories ? ExpectSuccess : ExpectTimeout, CancellationToken))
			.IsEqualTo(includeSubdirectories);

		await That(changedMs.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		await That(deletedMs.Wait(ExpectTimeout, CancellationToken)).IsFalse();

		await ThatIsSingleOrEmpty(createdBag, !isCreated);
		await ThatIsSingleOrEmpty(renamedBag, !includeSubdirectories);

		if (isCreated)
		{
			await That(createdBag.TryTake(out FileSystemEventArgs? createdEvent)).IsTrue();

			await That(createdEvent!)
				.Whose(x => x.ChangeType, it => it.IsEqualTo(WatcherChangeTypes.Created))
				.And
				.Whose(x => x.Name, it => it.IsEqualTo(expectedName))
				.And
				.Whose(x => x.FullPath, it => it.IsEqualTo(target));
		}

		if (includeSubdirectories)
		{
			await That(renamedBag.TryTake(out RenamedEventArgs? renamedEvent)).IsTrue();

			await That(renamedEvent!)
				.Whose(x => x.Name, it => it.IsEqualTo(expectedName))
				.And
				.Whose(x => x.FullPath, it => it.IsEqualTo(target))
				.And
				.Whose(x => x.OldName, it => it.IsEqualTo(expectedOldName))
				.And
				.Whose(x => x.OldFullPath, it => it.IsEqualTo(source));
		}
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task Linux_MoveToDifferentWatchedDirectory_ShouldNotInvokeAnyEvent(
		bool isDirectory)
	{
		Skip.IfNot(Test.RunsOnLinux);
		SkipIfLongRunningTestsShouldBeSkipped();

		(WatcherChangeTypes ChangeType, string? Name)[] events =
			await MoveToDifferentWatchedDirectory(isDirectory);

		await That(events).IsEmpty()
			.Because("the move happens below a directory that is not included");
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task Mac_MoveToDifferentWatchedDirectory_ShouldNotInvokeEventsForTheMove(
		bool isDirectory)
	{
		Skip.IfNot(Test.RunsOnMac,
			"Unlike the Linux variant, this ignores the Created events of the setup directories, because FSEvents can deliver them after the watcher started");
		SkipIfLongRunningTestsShouldBeSkipped();

		(WatcherChangeTypes ChangeType, string? Name)[] events =
			await MoveToDifferentWatchedDirectory(isDirectory);

		await That(events.Where(e => e is not { ChangeType: WatcherChangeTypes.Created, Name: MoveSourceDirectory or MoveAdjacentDirectory }))
			.IsEmpty()
			.Because("the move happens below a directory that is not included");
	}

	private const string MoveAdjacentDirectory = "adjacent";
	private const string MoveSourceDirectory = "source";

	private async Task<(WatcherChangeTypes ChangeType, string? Name)[]>
		MoveToDifferentWatchedDirectory(bool isDirectory)
	{
		FileSystem.Directory.CreateDirectory(MoveSourceDirectory);
		FileSystem.Directory.CreateDirectory(MoveAdjacentDirectory);
		string sourcePath = FileSystem.Path.Combine(MoveSourceDirectory, "entry");
		string targetPath = FileSystem.Path.Combine(MoveAdjacentDirectory, "entry");
		CreateEntry(sourcePath, isDirectory);
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath, "*");
		using FileSystemWatcherRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		MoveEntry(sourcePath, targetPath, isDirectory);

		await Task.Delay(EnsureTimeout, CancellationToken);
		return recorder.Events;
	}
}
