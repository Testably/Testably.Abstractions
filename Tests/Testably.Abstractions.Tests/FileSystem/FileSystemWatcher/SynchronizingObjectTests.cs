// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

using System.ComponentModel;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class SynchronizingObjectTests(FileSystemTestData testData)
	: FileSystemTestBase(testData)
{
	[Test]
	[Arguments(WatcherChangeTypes.Created)]
	[Arguments(WatcherChangeTypes.Changed)]
	[Arguments(WatcherChangeTypes.Deleted)]
	[Arguments(WatcherChangeTypes.Renamed)]
	public async Task SynchronizingObject_OnEvent_ShouldRaiseTheEventThroughTheSynchronizingObject(
		WatcherChangeTypes changeType)
	{
		const string fileName = "file";
		if (changeType != WatcherChangeTypes.Created)
		{
			FileSystem.File.WriteAllText(fileName, null);
		}

		RecordingSynchronizeInvoke invoker = new();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath, "*");
		sut.SynchronizingObject = invoker;
		sut.Subscribe(changeType, () =>
		{
			try
			{
				ms.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		});
		sut.EnableRaisingEvents = true;

		switch (changeType)
		{
			case WatcherChangeTypes.Created:
				FileSystem.File.WriteAllText(fileName, null);
				break;
			case WatcherChangeTypes.Changed:
				FileSystem.File.AppendAllText(fileName, "foo");
				break;
			case WatcherChangeTypes.Deleted:
				FileSystem.File.Delete(fileName);
				break;
			default:
				FileSystem.File.Move(fileName, "renamed");
				break;
		}

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(invoker.BeginInvokeCount).IsGreaterThan(0)
			.Because("the event must be raised through the synchronizing object");
	}

	[Test]
	public async Task SynchronizingObject_WhenInvokeIsNotRequired_ShouldRaiseTheEventDirectly()
	{
		const string fileName = "file";
		RecordingSynchronizeInvoke invoker = new() { InvokeRequired = false };
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(BasePath, "*");
		sut.SynchronizingObject = invoker;
		sut.Created += (_, _) =>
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
		sut.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText(fileName, null);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(invoker.BeginInvokeCount).IsEqualTo(0);
	}

	[Test]
	[AutoArguments]
	public async Task SynchronizingObject_OnError_ShouldRaiseTheErrorThroughTheSynchronizingObject(
		string path)
	{
#if !FEATURE_FILESYSTEMWATCHER_REPORTS_DELETED_DIRECTORY
		Skip.IfNot(Test.RunsOnWindows,
			"Before .NET 11 Linux and macOS do not report the removed directory");
#endif

		FileSystem.Directory.CreateDirectory(path);
		string fullPath = FileSystem.Path.GetFullPath(path);
		RecordingSynchronizeInvoke invoker = new();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(fullPath);
		sut.SynchronizingObject = invoker;
		sut.Error += (_, _) =>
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
		sut.EnableRaisingEvents = true;

		FileSystem.Directory.Delete(fullPath);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(invoker.BeginInvokeCount).IsGreaterThan(0)
			.Because("the error must be raised through the synchronizing object");
	}

	private sealed class RecordingSynchronizeInvoke : ISynchronizeInvoke
	{
		private int _beginInvokeCount;

		public int BeginInvokeCount => _beginInvokeCount;

		#region ISynchronizeInvoke Members

		/// <inheritdoc cref="ISynchronizeInvoke.InvokeRequired" />
		public bool InvokeRequired { get; set; } = true;

		/// <inheritdoc cref="ISynchronizeInvoke.BeginInvoke(Delegate, object[])" />
		public IAsyncResult BeginInvoke(Delegate method, object?[]? args)
		{
			Interlocked.Increment(ref _beginInvokeCount);
			object? result = method.DynamicInvoke(args);
			return new CompletedAsyncResult(result);
		}

		/// <inheritdoc cref="ISynchronizeInvoke.EndInvoke(IAsyncResult)" />
		public object? EndInvoke(IAsyncResult result)
			=> ((CompletedAsyncResult)result).Result;

		/// <inheritdoc cref="ISynchronizeInvoke.Invoke(Delegate, object[])" />
		public object? Invoke(Delegate method, object?[]? args)
			=> method.DynamicInvoke(args);

		#endregion

		private sealed class CompletedAsyncResult(object? result) : IAsyncResult
		{
			public object? Result { get; } = result;

			#region IAsyncResult Members

			/// <inheritdoc cref="IAsyncResult.AsyncState" />
			public object? AsyncState => null;

			/// <inheritdoc cref="IAsyncResult.AsyncWaitHandle" />
			public WaitHandle AsyncWaitHandle { get; } = new ManualResetEvent(true);

			/// <inheritdoc cref="IAsyncResult.CompletedSynchronously" />
			public bool CompletedSynchronously => true;

			/// <inheritdoc cref="IAsyncResult.IsCompleted" />
			public bool IsCompleted => true;

			#endregion
		}
	}
}
