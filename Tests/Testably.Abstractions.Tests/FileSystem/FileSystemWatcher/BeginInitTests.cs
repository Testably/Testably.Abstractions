// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class BeginInitTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task BeginInit_EnableRaisingEventsSet_ShouldNotRaiseEventsUntilEndInit(string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Created += Signal(ms);

		sut.BeginInit();
		sut.EnableRaisingEvents = true;
		FileSystem.File.WriteAllText(path, null);

		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
	}

	[Test]
	public async Task BeginInitEndInit_Repeated_ShouldKeepRaisingEventsDisabled()
	{
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);

		sut.BeginInit();
		sut.EndInit();
		sut.BeginInit();
		sut.EndInit();

		await That(sut.EnableRaisingEvents).IsFalse();
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task EndInit_EnableRaisingEventsSet_ShouldResumeRaisingEvents(
		bool setBeforeBeginInit)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Created += Signal(ms);
		if (setBeforeBeginInit)
		{
			sut.EnableRaisingEvents = true;
		}

		sut.BeginInit();
		if (!setBeforeBeginInit)
		{
			sut.EnableRaisingEvents = true;
		}

		sut.EndInit();
		FileSystem.File.WriteAllText("foo.txt", null);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_EnableRaisingEventsDisabledDuringInit_ShouldNotRestartTheWatcher(
		string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Created += Signal(ms);
		sut.EnableRaisingEvents = true;
		sut.BeginInit();
		sut.EnableRaisingEvents = false;

		sut.EndInit();
		FileSystem.File.WriteAllText(path, null);

		await That(sut.EnableRaisingEvents).IsFalse();
		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_EnableRaisingEventsNotSet_ShouldNotRaiseEvents(string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath);
		sut.Created += Signal(ms);

		sut.BeginInit();
		sut.EndInit();
		FileSystem.File.WriteAllText(path, null);

		await That(sut.EnableRaisingEvents).IsFalse();
		await That(ms.Wait(EnsureTimeout, CancellationToken)).IsFalse();
	}

	private static FileSystemEventHandler Signal(ManualResetEventSlim ms)
		=> (_, _) =>
		{
			try
			{
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
}
