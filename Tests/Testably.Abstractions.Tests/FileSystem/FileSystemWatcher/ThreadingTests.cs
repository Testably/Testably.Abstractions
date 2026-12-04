// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class ThreadingTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	public async Task Dispose_CalledInEventHandler_ShouldNotDeadlock()
	{
		const string fileName = "testfile.txt";
		FileSystem.File.WriteAllText(fileName, null);
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath, "*");
		sut.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
		sut.Changed += (_, _) =>
		{
			sut.Dispose();
			try
			{
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		sut.EnableRaisingEvents = true;

		FileSystem.File.AppendAllText(fileName, "foo");

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();

		void Act()
		{
			sut.EnableRaisingEvents = true;
		}

		await That(Act).Throws<ObjectDisposedException>();
	}

#if FEATURE_FILESYSTEMWATCHER_ADVANCED
	[Test]
	public async Task Filters_ModifiedConcurrentlyWithEvents_ShouldOnlyNotifyMatchingEntries()
	{
		string[] matching = ["first", "second"];
		const string other = "third";
		using ManualResetEventSlim ms = new();
		List<string> results = [];
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		foreach (string filter in matching)
		{
			sut.Filters.Add(filter);
		}

		sut.Created += (_, eventArgs) =>
		{
			lock (results)
			{
				results.Add(eventArgs.Name!);
				if (results.Count >= matching.Length)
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
		};
		using CancellationTokenSource cts = new();
		Task modifier = Task.Run(() =>
		{
			string otherFilter = Guid.NewGuid().ToString("N");
			while (!cts.IsCancellationRequested)
			{
				sut.Filters.Add(otherFilter);
				sut.Filters.RemoveAt(matching.Length);
			}
		}, CancellationToken);
		sut.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(other, null);
		FileSystem.File.WriteAllText(matching[0], null);
		FileSystem.File.WriteAllText(matching[1], null);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		cts.Cancel();
		await modifier;

		string[] snapshot;
		lock (results)
		{
			snapshot = results.ToArray();
		}

		await That(snapshot).IsEqualTo(matching).InAnyOrder();
	}
#endif
}
