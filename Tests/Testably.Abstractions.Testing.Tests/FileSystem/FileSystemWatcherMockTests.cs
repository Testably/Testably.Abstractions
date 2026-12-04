// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: some tests in this file are adapted from the System.IO.FileSystemWatcher
// tests in dotnet/runtime (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the
// Testably file systems.

using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using Testably.Abstractions.Testing.Initializer;

namespace Testably.Abstractions.Testing.Tests.FileSystem;

[NotInParallel(nameof(RealFileSystem))]
public sealed class FileSystemWatcherMockTests : IDisposable
{
	#region Test Setup

	/// <summary>
	///     Default number of messages before the buffer overflows is 64:<br />
	///     <c>internal buffer size / bytes per message = 8192 / 128 = 64</c>
	/// </summary>
	public static readonly int DefaultMaxMessages = 64;

	public string BasePath => _directoryCleaner.BasePath;
	public MockFileSystem FileSystem { get; }
	private readonly IDirectoryCleaner _directoryCleaner;

	public FileSystemWatcherMockTests()
	{
		FileSystem = new MockFileSystem();
		_directoryCleaner = FileSystem.SetCurrentDirectoryToEmptyTemporaryDirectory();
		FileSystem.Initialize();
	}

	/// <inheritdoc cref="IDisposable.Dispose()" />
	public void Dispose()
		=> _directoryCleaner.Dispose();

	#endregion

	[Test]
	[AutoArguments]
	public async Task EnableRaisingEvents_ReenabledAfterEventHandlerThrew_ShouldDeliverEventsAgain(
		string path)
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		await RaiseEventInThrowingHandler(fileSystemWatcher);
		using ManualResetEventSlim created = new();
		fileSystemWatcher.Created += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				created.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		fileSystemWatcher.EnableRaisingEvents = false;
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.CreateDirectory(path);

		await That(created.Wait(10000, TestContext.Current!.Execution.CancellationToken)).IsTrue()
			.Because("disabling and enabling the watcher should restart the delivery that ended when the handler threw");
	}

	[Test]
	[AutoArguments]
	public async Task Error_AfterEventHandlerThrew_ShouldNotBeTriggered(string path)
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		await RaiseEventInThrowingHandler(fileSystemWatcher);
		using ManualResetEventSlim error = new();
		fileSystemWatcher.Error += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				error.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};

		FileSystem.Directory.CreateDirectory(path);

		await That(error.Wait(200, TestContext.Current!.Execution.CancellationToken)).IsFalse()
			.Because("the delivery ended because the handler threw, not because the buffer overflowed");
	}

	[Test]
	[AutoArguments]
	public async Task Error_DefaultTo64Messages_ShouldBeTriggeredWhenBufferOverflows(
		string path)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		FileSystem.Directory.CreateDirectory(path);
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		using ManualResetEventSlim block1 = new();
		using ManualResetEventSlim block2 = new();
		ErrorEventArgs? result = null;
		fileSystemWatcher.Error += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				block1.Set();
				// ReSharper disable once AccessToDisposedClosure
				block2.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Deleted += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				block1.Wait(10000, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.Delete(path);
		for (int i = 0; i <= DefaultMaxMessages; i++)
		{
			if (block1.IsSet)
			{
				break;
			}

			FileSystem.Directory.CreateDirectory($"{i}_{path}");
		}

		await That(block2.Wait(10000, TestContext.Current!.Execution.CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.GetException()).IsExactly<InternalBufferOverflowException>();
	}

	[Test]
	[AutoArguments(4096)]
	[AutoArguments(8192)]
	public async Task Error_ShouldBeTriggeredWhenBufferOverflows(
		int internalBufferSize, string path)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		int maxMessages = internalBufferSize / 128;
		FileSystem.Directory.CreateDirectory(path);
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		using ManualResetEventSlim block1 = new();
		using ManualResetEventSlim block2 = new();
		ErrorEventArgs? result = null;
		fileSystemWatcher.Error += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				block1.Set();
				// ReSharper disable once AccessToDisposedClosure
				block2.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Deleted += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				block1.Wait(30000, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.InternalBufferSize = internalBufferSize;
		FileSystem.Directory.Delete(path);
		for (int i = 0; i <= maxMessages; i++)
		{
			if (block1.IsSet)
			{
				break;
			}

			FileSystem.Directory.CreateDirectory($"{i}_{path}");
		}

		await That(block2.Wait(30000, TestContext.Current!.Execution.CancellationToken)).IsTrue();
		await That(result).IsNotNull();
		await That(result!.GetException()).IsExactly<InternalBufferOverflowException>();
	}

	[Test]
	[AutoArguments]
	public async Task Error_WithSynchronizingObject_ShouldBeRaisedThroughTheSynchronizingObject(
		string path)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		const int internalBufferSize = 4096;
		int maxMessages = internalBufferSize / 128;
		FileSystem.Directory.CreateDirectory(path);
		RecordingSynchronizeInvoke invoker = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		using ManualResetEventSlim block1 = new();
		using ManualResetEventSlim block2 = new();
		int invocationsOfErrorHandler = 0;
		fileSystemWatcher.SynchronizingObject = invoker;
		fileSystemWatcher.Error += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				invocationsOfErrorHandler = invoker.BeginInvokeCount;
				block1.Set();
				// ReSharper disable once AccessToDisposedClosure
				block2.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Deleted += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				block1.Wait(30000, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.InternalBufferSize = internalBufferSize;
		FileSystem.Directory.Delete(path);
		for (int i = 0; i <= maxMessages; i++)
		{
			if (block1.IsSet)
			{
				break;
			}

			FileSystem.Directory.CreateDirectory($"{i}_{path}");
		}

		await That(block2.Wait(30000, cancellationToken)).IsTrue();
		await That(invocationsOfErrorHandler).IsGreaterThan(0)
			.Because("the error must be raised through the synchronizing object");
	}

#if FEATURE_FILESYSTEMWATCHER_ADVANCED
	[Test]
	[AutoArguments]
	public async Task Filter_ShouldResetFiltersToOnlyContainASingleValue(
		string[] filters, string expectedFilter)
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		foreach (string filter in filters)
		{
			fileSystemWatcher.Filters.Add(filter);
		}

		await That(fileSystemWatcher.Filters.Count).IsEqualTo(filters.Length);

		fileSystemWatcher.Filter = expectedFilter;

		await That(fileSystemWatcher.Filters.Count).IsEqualTo(1);
		await That(fileSystemWatcher.Filters).HasSingle().Because(expectedFilter);
		await That(fileSystemWatcher.Filter).IsEqualTo(expectedFilter);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task InternalBufferSize_ShouldResetQueue(string path1, string path2)
	{
		CancellationToken cancellationToken = TestContext.Current!.Execution.CancellationToken;
		Skip.If(true, "Brittle test fails on build system (disabled in #284)");

		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		using ManualResetEventSlim block1 = new();
		using ManualResetEventSlim block2 = new();
		ErrorEventArgs result = null!;
		fileSystemWatcher.Error += (_, eventArgs) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				result = eventArgs;
				block1.Set();
				// ReSharper disable once AccessToDisposedClosure
				block2.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.Created += (_, _) =>
		{
			// ReSharper disable once AccessToDisposedClosure
			try
			{
				block1.Wait(100, cancellationToken);
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;
		FileSystem.Directory.CreateDirectory(path1);
		for (int i = 0; i < DefaultMaxMessages; i++)
		{
			if (block1.IsSet)
			{
				break;
			}

			FileSystem.Directory.CreateDirectory($"{i}_{path1}");
		}

		fileSystemWatcher.InternalBufferSize = 4196;
		FileSystem.Directory.CreateDirectory(path2);
		for (int i = 0; i < 4196 / 128; i++)
		{
			if (block1.IsSet)
			{
				break;
			}

			FileSystem.Directory.CreateDirectory($"{i}_{path2}");
		}

		await That(block2.Wait(100, TestContext.Current!.Execution.CancellationToken)).IsFalse();
		await That(result).IsNull();
	}

	[Test]
	[Arguments(nameof(IFileSystemWatcher.BeginInit))]
	[Arguments(nameof(IFileSystemWatcher.Dispose))]
	[Arguments(nameof(IFileSystemWatcher.EnableRaisingEvents))]
	[Arguments(nameof(IFileSystemWatcher.EndInit))]
	[Arguments(nameof(IFileSystemWatcher.InternalBufferSize))]
	public async Task MemberThatStopsTheWatcher_AfterEventHandlerThrew_ShouldNotThrow(
		string member)
	{
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		await RaiseEventInThrowingHandler(fileSystemWatcher);

		void Act()
		{
			switch (member)
			{
				case nameof(IFileSystemWatcher.BeginInit):
					fileSystemWatcher.BeginInit();
					break;
				case nameof(IFileSystemWatcher.Dispose):
					fileSystemWatcher.Dispose();
					break;
				case nameof(IFileSystemWatcher.EnableRaisingEvents):
					fileSystemWatcher.EnableRaisingEvents = false;
					break;
				case nameof(IFileSystemWatcher.EndInit):
					fileSystemWatcher.EndInit();
					break;
				case nameof(IFileSystemWatcher.InternalBufferSize):
					fileSystemWatcher.InternalBufferSize = 4096;
					break;
			}
		}

		await That(Act).DoesNotThrow();
	}

	private async Task RaiseEventInThrowingHandler(IFileSystemWatcher fileSystemWatcher)
	{
		using ManualResetEventSlim invoked = new();
		void ThrowingHandler(object sender, FileSystemEventArgs e)
		{
			invoked.Set();
			throw new InvalidOperationException("handler failed");
		}

		fileSystemWatcher.Created += ThrowingHandler;
		fileSystemWatcher.EnableRaisingEvents = true;
		CancellationTokenSource deliveryCancellation = (CancellationTokenSource)fileSystemWatcher
			.GetType()
			.GetField("_cancellationTokenSource", BindingFlags.Instance | BindingFlags.NonPublic)!
			.GetValue(fileSystemWatcher)!;
		FileSystem.Directory.CreateDirectory("throwing-handler");
		await That(invoked.Wait(10000, TestContext.Current!.Execution.CancellationToken)).IsTrue();
		fileSystemWatcher.Created -= ThrowingHandler;

		Stopwatch stopwatch = Stopwatch.StartNew();
		while (!IsDisposed(deliveryCancellation) && stopwatch.Elapsed < TimeSpan.FromSeconds(10))
		{
			await Task.Delay(10, TestContext.Current!.Execution.CancellationToken);
		}

		await That(IsDisposed(deliveryCancellation)).IsTrue()
			.Because("the delivery task disposes its token source once it ended because the handler threw");

		static bool IsDisposed(CancellationTokenSource source)
		{
			try
			{
				_ = source.Token;
				return false;
			}
			catch (ObjectDisposedException)
			{
				return true;
			}
		}
	}

#if CAN_SIMULATE_OTHER_OS
	public sealed class EventArgsTests
	{
		[Test]
		[AutoArguments(SimulationMode.Linux)]
		[AutoArguments(SimulationMode.MacOS)]
		[AutoArguments(SimulationMode.Windows)]
		public async Task FileSystemEventArgs_ShouldUseDirectorySeparatorFromSimulatedFileSystem(
			SimulationMode simulationMode, string parentDirectory, string directoryName)
		{
			MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(simulationMode));
			fileSystem.Directory.CreateDirectory(parentDirectory);
			FileSystemEventArgs? result = null;
			string expectedFullPath = fileSystem.Path.GetFullPath(
				fileSystem.Path.Combine(parentDirectory, directoryName));

			using IFileSystemWatcher fileSystemWatcher =
				fileSystem.FileSystemWatcher.New(fileSystem.Path.GetFullPath(parentDirectory));
			using ManualResetEventSlim ms = new();
			fileSystemWatcher.Created += (_, eventArgs) =>
			{
				result = eventArgs;
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					ms.Set();
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			};
			fileSystemWatcher.NotifyFilter = NotifyFilters.DirectoryName;
			fileSystemWatcher.EnableRaisingEvents = true;
			fileSystem.Directory.CreateDirectory(expectedFullPath);
			ms.Wait(30000, TestContext.Current!.Execution.CancellationToken);

			await That(result).IsNotNull();
			await That(result!.FullPath).IsEqualTo(expectedFullPath);
			await That(result.Name).IsEqualTo(directoryName);
			await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Created);
		}
#endif

#if CAN_SIMULATE_OTHER_OS
		[Test]
		[AutoArguments(SimulationMode.Linux)]
		[AutoArguments(SimulationMode.MacOS)]
		[AutoArguments(SimulationMode.Windows)]
		public async Task RenamedEventArgs_ShouldUseDirectorySeparatorFromSimulatedFileSystem(
			SimulationMode simulationMode, string parentDirectory,
			string sourceName, string destinationName)
		{
			MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(simulationMode));
			fileSystem.Directory.CreateDirectory(parentDirectory);
			RenamedEventArgs? result = null;
			string expectedOldFullPath = fileSystem.Path.GetFullPath(
				fileSystem.Path.Combine(parentDirectory, sourceName));
			string expectedFullPath = fileSystem.Path.GetFullPath(
				fileSystem.Path.Combine(parentDirectory, destinationName));
			fileSystem.Directory.CreateDirectory(parentDirectory);
			fileSystem.File.WriteAllText(expectedOldFullPath, "foo");

			using IFileSystemWatcher fileSystemWatcher =
				fileSystem.FileSystemWatcher.New(fileSystem.Path.GetFullPath(parentDirectory));
			using ManualResetEventSlim ms = new();
			fileSystemWatcher.Renamed += (_, eventArgs) =>
			{
				result = eventArgs;
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					ms.Set();
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			};
			fileSystemWatcher.NotifyFilter = NotifyFilters.FileName;
			fileSystemWatcher.EnableRaisingEvents = true;
			fileSystem.File.Move(expectedOldFullPath, expectedFullPath);
			ms.Wait(30000, TestContext.Current!.Execution.CancellationToken);

			await That(result).IsNotNull();
			await That(result!.FullPath).IsEqualTo(expectedFullPath);
			await That(result.Name).IsEqualTo(destinationName);
			await That(result!.OldFullPath).IsEqualTo(expectedOldFullPath);
			await That(result.OldName).IsEqualTo(sourceName);
			await That(result.ChangeType).IsEqualTo(WatcherChangeTypes.Renamed);
		}
	}
#endif

	private sealed class RecordingSynchronizeInvoke : ISynchronizeInvoke
	{
		private int _beginInvokeCount;

		public int BeginInvokeCount => Volatile.Read(ref _beginInvokeCount);

		#region ISynchronizeInvoke Members

		/// <inheritdoc cref="ISynchronizeInvoke.InvokeRequired" />
		public bool InvokeRequired => true;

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
