// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class MultipleWatchersTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[Arguments(WatcherChangeTypes.Created)]
	[Arguments(WatcherChangeTypes.Deleted)]
	[Arguments(WatcherChangeTypes.Changed)]
	[Arguments(WatcherChangeTypes.Renamed)]
	public async Task EnableRaisingEvents_DisabledOnOneWatcher_ShouldNotAffectTheOtherWatchers(
		WatcherChangeTypes changeType)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		const string fileName = "file";
		const string renamedFileName = "renamed";
		bool renamed = false;
		Action trigger;
		Action? undo = null;
		switch (changeType)
		{
			case WatcherChangeTypes.Created:
				trigger = () => FileSystem.File.WriteAllText(fileName, null);
				undo = () => FileSystem.File.Delete(fileName);
				break;
			case WatcherChangeTypes.Deleted:
				FileSystem.File.WriteAllText(fileName, null);
				trigger = () => FileSystem.File.Delete(fileName);
				undo = () => FileSystem.File.WriteAllText(fileName, null);
				break;
			case WatcherChangeTypes.Changed:
				FileSystem.File.WriteAllText(fileName, null);
				trigger = () => FileSystem.File.AppendAllText(fileName, "foo");
				break;
			default:
				FileSystem.File.WriteAllText(fileName, null);
				trigger = () =>
				{
					FileSystem.File.Move(
						renamed ? renamedFileName : fileName,
						renamed ? fileName : renamedFileName);
					renamed = !renamed;
				};
				break;
		}

		using WatcherProbes probes = new(FileSystem, BasePath, 3, changeType);
		probes.EnableAll();

		trigger();

		await That(probes.WaitForAll(ExpectSuccess, CancellationToken)).IsTrue();

		await Task.Delay(EnsureTimeout, CancellationToken);
		probes.ResetAll();
		probes.Watchers[0].EnableRaisingEvents = false;
		undo?.Invoke();
		trigger();

		await That(probes.Signals[0].Wait(EnsureTimeout, CancellationToken)).IsFalse()
			.Because("the disabled watcher must not notify");
		await That(probes.Signals[1].Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(probes.Signals[2].Wait(ExpectSuccess, CancellationToken)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task Watchers_OnDifferentDirectories_ShouldOnlyNotifyTheWatcherOfTheirDirectory(
		string directory1, string directory2, string fileName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.Directory.CreateDirectory(directory1);
		FileSystem.Directory.CreateDirectory(directory2);
		using ManualResetEventSlim ms1 = new();
		using ManualResetEventSlim ms2 = new();
		using IFileSystemWatcher watcher1 =
			FileSystem.FileSystemWatcher.New(directory1, "*");
		using IFileSystemWatcher watcher2 =
			FileSystem.FileSystemWatcher.New(directory2, "*");
		watcher1.Subscribe(WatcherChangeTypes.Created, () => Signal(ms1));
		watcher2.Subscribe(WatcherChangeTypes.Created, () => Signal(ms2));
		watcher1.EnableRaisingEvents = true;
		watcher2.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(FileSystem.Path.Combine(directory1, fileName), null);

		await That(ms1.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(ms2.Wait(EnsureTimeout, CancellationToken)).IsFalse();
		ms1.Reset();

		FileSystem.File.WriteAllText(FileSystem.Path.Combine(directory2, fileName), null);

		await That(ms2.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(ms1.Wait(EnsureTimeout, CancellationToken)).IsFalse();
	}

	[Test]
	[Arguments(true)]
	[Arguments(false)]
	public async Task EnableRaisingEvents_ManyWatchersRestarted_ShouldNotifyOnlyEnabledWatchers(
		bool useExistingWatchers)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		const string fileName = "file";
		const int count = 64;
		using WatcherProbes probes = new(FileSystem, BasePath, count, WatcherChangeTypes.Created);
		probes.EnableAll();

		FileSystem.File.WriteAllText(fileName, null);

		await That(probes.WaitForAll(ExpectSuccess, CancellationToken)).IsTrue();

		FileSystem.File.Delete(fileName);
		probes.DisableAll();
		await Task.Delay(EnsureTimeout, CancellationToken);
		probes.ResetAll();
		FileSystem.File.WriteAllText(fileName, null);
		await Task.Delay(EnsureTimeout, CancellationToken);

		await That(probes.Signals.Any(signal => signal.IsSet)).IsFalse()
			.Because("all watchers are disabled");
		FileSystem.File.Delete(fileName);

		if (useExistingWatchers)
		{
			probes.ResetAll();
			probes.EnableAll();
			FileSystem.File.WriteAllText(fileName, null);

			await That(probes.WaitForAll(ExpectSuccess, CancellationToken)).IsTrue();
		}
		else
		{
			using WatcherProbes newProbes =
				new(FileSystem, BasePath, count, WatcherChangeTypes.Created);
			newProbes.EnableAll();
			FileSystem.File.WriteAllText(fileName, null);

			await That(newProbes.WaitForAll(ExpectSuccess, CancellationToken)).IsTrue();
		}
	}

	private static void Signal(ManualResetEventSlim ms)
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

	private sealed class WatcherProbes : IDisposable
	{
		public WatcherProbes(IFileSystem fileSystem, string path, int count,
			WatcherChangeTypes changeType)
		{
			for (int i = 0; i < count; i++)
			{
				ManualResetEventSlim signal = new();
				IFileSystemWatcher watcher = fileSystem.FileSystemWatcher.New(path, "*");
				watcher.Subscribe(changeType, () => Signal(signal));
				Signals.Add(signal);
				Watchers.Add(watcher);
			}
		}

		public List<ManualResetEventSlim> Signals { get; } = [];

		public List<IFileSystemWatcher> Watchers { get; } = [];

		public void DisableAll()
		{
			foreach (IFileSystemWatcher watcher in Watchers)
			{
				watcher.EnableRaisingEvents = false;
			}
		}

		public void EnableAll()
		{
			foreach (IFileSystemWatcher watcher in Watchers)
			{
				watcher.EnableRaisingEvents = true;
			}
		}

		public void ResetAll()
		{
			foreach (ManualResetEventSlim signal in Signals)
			{
				signal.Reset();
			}
		}

		public bool WaitForAll(int timeoutInMilliseconds, CancellationToken cancellationToken)
		{
			DateTime end = DateTime.UtcNow.AddMilliseconds(timeoutInMilliseconds);
			foreach (ManualResetEventSlim signal in Signals)
			{
				int remaining = Math.Max(0, (int)(end - DateTime.UtcNow).TotalMilliseconds);
				if (!signal.Wait(remaining, cancellationToken))
				{
					return false;
				}
			}

			return true;
		}

		#region IDisposable Members

		/// <inheritdoc cref="IDisposable.Dispose()" />
		public void Dispose()
		{
			foreach (IFileSystemWatcher watcher in Watchers)
			{
				watcher.Dispose();
			}

			foreach (ManualResetEventSlim signal in Signals)
			{
				signal.Dispose();
			}
		}

		#endregion
	}
}
