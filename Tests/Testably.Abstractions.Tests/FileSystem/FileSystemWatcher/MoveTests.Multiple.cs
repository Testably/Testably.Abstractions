// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

public partial class MoveTests
{
	#pragma warning disable MA0018
	public static IEnumerable<(int, bool)> GetEntryCountsForFilesAndDirectories()
	{
		for (int count = 1; count <= 3; count++)
		{
			yield return (count, false);
			yield return (count, true);
		}
	}
	#pragma warning restore MA0018

	[Test]
	[MethodDataSource(nameof(GetEntryCountsForFilesAndDirectories))]
	public async Task MoveMultiple_FromWatchedToOutside_ShouldInvokeDeletedForEachEntry(
		int count, bool isDirectory)
	{
		const string watched = "watched";
		const string outside = "outside";
		string[] names = Enumerable.Range(0, count).Select(i => $"entry{i}").ToArray();
		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.Directory.CreateDirectory(outside);
		foreach (string name in names)
		{
			CreateEntry(FileSystem.Path.Combine(watched, name), isDirectory);
		}

		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(watched, "*");
		using FileSystemWatcherRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		foreach (string name in names)
		{
			MoveEntry(FileSystem.Path.Combine(watched, name),
				FileSystem.Path.Combine(outside, name), isDirectory);
		}

		bool result = await recorder.WaitUntil(
			events => names.All(name => events.Contains((WatcherChangeTypes.Deleted, name))),
			ExpectSuccess, CancellationToken);
		await That(result).IsTrue();
		await That(recorder.Events.Where(e => e.ChangeType == WatcherChangeTypes.Renamed))
			.IsEmpty();
	}

	[Test]
	[MethodDataSource(nameof(GetEntryCountsForFilesAndDirectories))]
	public async Task MoveMultiple_FromOutsideToWatched_ShouldInvokeCreatedForEachEntry(
		int count, bool isDirectory)
	{
		const string watched = "watched";
		const string outside = "outside";
		string[] names = Enumerable.Range(0, count).Select(i => $"entry{i}").ToArray();
		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.Directory.CreateDirectory(outside);
		foreach (string name in names)
		{
			CreateEntry(FileSystem.Path.Combine(outside, name), isDirectory);
		}

		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(watched, "*");
		using FileSystemWatcherRecorder recorder = new(fileSystemWatcher);
		fileSystemWatcher.EnableRaisingEvents = true;

		foreach (string name in names)
		{
			MoveEntry(FileSystem.Path.Combine(outside, name),
				FileSystem.Path.Combine(watched, name), isDirectory);
		}

		bool result = await recorder.WaitUntil(
			events => names.All(name => events.Contains((WatcherChangeTypes.Created, name))),
			ExpectSuccess, CancellationToken);
		await That(result).IsTrue();
		await That(recorder.Events.Where(e => e.ChangeType == WatcherChangeTypes.Renamed))
			.IsEmpty();
	}

	private void CreateEntry(string path, bool isDirectory)
	{
		if (isDirectory)
		{
			FileSystem.Directory.CreateDirectory(path);
		}
		else
		{
			FileSystem.File.WriteAllText(path, null);
		}
	}

	private void MoveEntry(string source, string destination, bool isDirectory)
	{
		if (isDirectory)
		{
			FileSystem.Directory.Move(source, destination);
		}
		else
		{
			FileSystem.File.Move(source, destination);
		}
	}
}
