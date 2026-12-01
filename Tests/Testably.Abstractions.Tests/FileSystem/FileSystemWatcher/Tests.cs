using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class Tests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task BeginInit_ShouldStopListening(string path)
	{
		FileSystem.Initialize();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystemWatcher.BeginInit();

		fileSystemWatcher.InternalBufferSize = 5000;

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
		try
		{
			_ = Task.Run(async () =>
			{
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					while (!ms.IsSet)
					{
						await Task.Delay(10, CancellationToken);
						FileSystem.Directory.CreateDirectory(path);
						FileSystem.Directory.Delete(path);
					}
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			}, CancellationToken);
			IWaitForChangedResult result =
				fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Created, 250);

			await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
			await That(result.TimedOut).IsTrue();
			await That(result.ChangeType).IsEqualTo(0);
			await That(result.Name).IsNull();
			await That(result.OldName).IsNull();
		}
		finally
		{
			ms.Set();
		}
	}

	[Test]
	public async Task Container_ShouldBeInitializedWithNull()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		await That(fileSystemWatcher.Container).IsNull();
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_ShouldRestartListening(string path)
	{
		FileSystem.Initialize();
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.BeginInit();

		fileSystemWatcher.EndInit();

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
		try
		{
			_ = Task.Run(async () =>
			{
				// ReSharper disable once AccessToDisposedClosure
				try
				{
					while (!ms.IsSet)
					{
						await Task.Delay(10, CancellationToken);
						FileSystem.Directory.CreateDirectory(path);
						FileSystem.Directory.Delete(path);
					}
				}
				catch (ObjectDisposedException)
				{
					// Ignore any ObjectDisposedException
				}
			}, CancellationToken);
			IWaitForChangedResult result =
				fileSystemWatcher.WaitForChanged(WatcherChangeTypes.Created, ExpectSuccess);

			await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
			await That(result.TimedOut).IsFalse();
		}
		finally
		{
			ms.Set();
		}
	}

	[Test]
	public async Task InternalBufferSize_ChangesExcludedByNotifyFilter_ShouldNotOverflow()
	{
		FileSystem.Initialize();
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim lastCreated = new();
		int errorCount = 0;
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.InternalBufferSize = 4096;
		fileSystemWatcher.NotifyFilter = NotifyFilters.DirectoryName;
		fileSystemWatcher.Created += (_, e) =>
		{
			// ReSharper disable AccessToDisposedClosure
			try
			{
				if (string.Equals(e.Name, "first", StringComparison.Ordinal))
				{
					blocked.Set();
					release.Wait(ExpectSuccess, CancellationToken);
				}
				else if (string.Equals(e.Name, "last", StringComparison.Ordinal))
				{
					lastCreated.Set();
				}
			}
			catch (Exception ex) when (ex is ObjectDisposedException or OperationCanceledException)
			{
				// Ignore exceptions after the test completed
			}
			// ReSharper restore AccessToDisposedClosure
		};
		fileSystemWatcher.Error += (_, _) => Interlocked.Increment(ref errorCount);
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.Directory.CreateDirectory("first");
		await That(blocked.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		for (int i = 0; i < 100; i++)
		{
			FileSystem.File.WriteAllText($"file-{i}.txt", "content");
		}

		release.Set();
		FileSystem.Directory.CreateDirectory("last");

		await That(lastCreated.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(Volatile.Read(ref errorCount)).IsEqualTo(0)
			.Because("file changes excluded by the NotifyFilter must not fill the internal buffer");
	}

	[Test]
	[AutoArguments]
	public async Task EndInit_WithoutPath_ShouldNotStartListening(string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();
		fileSystemWatcher.IncludeSubdirectories = true;
		fileSystemWatcher.Created += (_, _) => SetIgnoringDisposed(ms);
		fileSystemWatcher.Error += (_, _) => SetIgnoringDisposed(ms);
		fileSystemWatcher.BeginInit();
		fileSystemWatcher.EnableRaisingEvents = true;

		fileSystemWatcher.EndInit();
		FileSystem.Directory.CreateDirectory(path);

		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
		await That(ms.Wait(ExpectTimeout, CancellationToken)).IsFalse()
			.Because("EndInit only starts a watcher that has a path");

		static void SetIgnoringDisposed(ManualResetEventSlim ms)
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

	[Test]
	[AutoArguments]
	public async Task EndInit_WithoutPath_SetPathAfterwards_ShouldStartListening(string path)
	{
		using ManualResetEventSlim ms = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New();
		fileSystemWatcher.Created += (_, _) =>
		{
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
		fileSystemWatcher.BeginInit();
		fileSystemWatcher.EnableRaisingEvents = true;
		fileSystemWatcher.EndInit();

		fileSystemWatcher.Path = BasePath;
		FileSystem.Directory.CreateDirectory(path);

		await That(ms.Wait(ExpectSuccess, CancellationToken)).IsTrue()
			.Because("setting the path restarts an enabled watcher");
	}

	[Test]
	[Arguments(-1, 4096)]
	[Arguments(4095, 4096)]
	[Arguments(4097, 4097)]
	public async Task InternalBufferSize_ShouldAtLeastHave4096Bytes(
		int bytes, int expectedBytes)
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.InternalBufferSize = bytes;

		await That(fileSystemWatcher.InternalBufferSize).IsEqualTo(expectedBytes);
	}

	[Test]
	[Arguments(false, "unrelated")]
	[Arguments(true, "unrelated")]
	[Arguments(true, "watched-other")]
	public async Task InternalBufferSize_ShouldNotBeFilledByChangesOutsideTheWatchedPath(
		bool includeSubdirectories, string unrelatedFolder)
	{
		const int unrelatedChanges = 1000;
		const string firstFolder = "first";
		const string lastFolder = "last";
		FileSystem.Initialize();
		string watched = FileSystem.Path.Combine(BasePath, "watched");
		string unrelated = FileSystem.Path.Combine(BasePath, unrelatedFolder);
		FileSystem.Directory.CreateDirectory(watched);
		FileSystem.Directory.CreateDirectory(unrelated);
		using ManualResetEventSlim blocked = new();
		using ManualResetEventSlim release = new();
		using ManualResetEventSlim lastCreated = new();
		List<Exception> errors = [];
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(watched);
		fileSystemWatcher.InternalBufferSize = 4096;
		fileSystemWatcher.IncludeSubdirectories = includeSubdirectories;

		fileSystemWatcher.Created += (_, args) =>
		{
			// ReSharper disable AccessToDisposedClosure
			switch (args.Name)
			{
				case firstFolder:
					// Blocks the delivery of events, like a starved thread, while the unrelated changes happen.
					blocked.Set();
					release.Wait(ExpectSuccess, CancellationToken);
					break;
				case lastFolder:
					lastCreated.Set();
					break;
			}
			// ReSharper restore AccessToDisposedClosure
		};

		fileSystemWatcher.Error += (_, args) =>
		{
			lock (errors)
			{
				errors.Add(args.GetException());
			}
		};

		fileSystemWatcher.EnableRaisingEvents = true;

		try
		{
			FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(watched, firstFolder));
			await That(blocked.Wait(ExpectSuccess, CancellationToken)).IsTrue();

			for (int i = 0; i < unrelatedChanges; i++)
			{
				// ReSharper disable once MethodHasAsyncOverload
				FileSystem.File.WriteAllText(FileSystem.Path.Combine(unrelated, $"file-{i}.txt"), "content");
			}
		}
		finally
		{
			release.Set();
		}

		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(watched, lastFolder));

		await That(lastCreated.Wait(ExpectSuccess, CancellationToken)).IsTrue();

		Exception[] reported;

		lock (errors)
		{
			reported = [..errors];
		}

		// The unrelated changes are outside the watched path, so the real file systems never report them to the
		// watcher, and they cannot overflow its buffer.
		await That(reported).IsEmpty();
	}

	[Test]
	public async Task Site_ShouldBeInitializedWithNull()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		await That(fileSystemWatcher.Site).IsNull();
	}

	[Test]
	public async Task Site_ShouldBeWritable()
	{
		ISite site = new MockSite();
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.Site = site;

		await That(fileSystemWatcher.Site).IsEqualTo(site);
	}

	[Test]
	public async Task SynchronizingObject_ShouldBeInitializedWithNull()
	{
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		await That(fileSystemWatcher.SynchronizingObject).IsNull();
	}

	[Test]
	public async Task SynchronizingObject_ShouldBeWritable()
	{
		ISynchronizeInvoke synchronizingObject = new MockSynchronizeInvoke();
		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher =
			FileSystem.FileSystemWatcher.New(BasePath);

		fileSystemWatcher.SynchronizingObject = synchronizingObject;

		await That(fileSystemWatcher.SynchronizingObject).IsEqualTo(synchronizingObject);
	}

	private sealed class MockSite : ISite
	{
		public MockSite()
		{
			Component = new ComponentMock(this);
			Container = new ContainerMock();
		}

		#region ISite Members

		/// <inheritdoc cref="ISite.Component" />
		public IComponent Component { get; }

		/// <inheritdoc cref="ISite.Container" />
		public IContainer Container { get; }

		/// <inheritdoc cref="ISite.DesignMode" />
		public bool DesignMode => true;

		/// <inheritdoc cref="ISite.Name" />
		public string? Name { get; set; } = "";

		/// <inheritdoc cref="ISite.GetService(Type)" />
		public object GetService(Type serviceType)
			=> throw new NotSupportedException();

		#endregion

		private sealed class ContainerMock : IContainer
		{
			#region IContainer Members

			/// <inheritdoc cref="IContainer.Components" />
			public ComponentCollection Components
				=> throw new NotSupportedException();

			/// <inheritdoc cref="IContainer.Add(IComponent?)" />
			public void Add(IComponent? component)
			{
				// Ignore any call in tests
			}

			/// <inheritdoc cref="IContainer.Add(IComponent?, string?)" />
			public void Add(IComponent? component, string? name)
			{
				// Ignore any call in tests
			}

			/// <inheritdoc cref="IDisposable.Dispose()" />
			public void Dispose()
			{
				// Ignore any call in tests
			}

			/// <inheritdoc cref="IContainer.Remove(IComponent?)" />
			public void Remove(IComponent? component)
			{
				// Ignore any call in tests
			}

			#endregion
		}

		private sealed class ComponentMock(ISite site) : IComponent
		{
			#region IComponent Members

			/// <inheritdoc cref="IComponent.Site" />
			public ISite? Site { get; set; } = site;

			/// <inheritdoc cref="IDisposable.Dispose()" />
			public void Dispose()
			{
				// Ignore any call in tests
			}

			#pragma warning disable CS0067 // Event is required by the interface
			/// <inheritdoc cref="IComponent.Disposed" />
			public event EventHandler? Disposed;
			#pragma warning restore CS0067

			#endregion
		}
	}

	private sealed class MockSynchronizeInvoke : ISynchronizeInvoke
	{
		#region ISynchronizeInvoke Members

		/// <inheritdoc cref="ISynchronizeInvoke.InvokeRequired" />
		public bool InvokeRequired
			=> true;

		/// <inheritdoc cref="ISynchronizeInvoke.BeginInvoke(Delegate, object[])" />
		public IAsyncResult BeginInvoke(Delegate method, object?[]? args)
			=> throw new NotSupportedException();

		/// <inheritdoc cref="ISynchronizeInvoke.EndInvoke(IAsyncResult)" />
		public object EndInvoke(IAsyncResult result)
			=> throw new NotSupportedException();

		/// <inheritdoc cref="ISynchronizeInvoke.Invoke(Delegate, object[])" />
		// ReSharper disable once ReturnTypeCanBeNotNullable
		public object? Invoke(Delegate method, object?[]? args)
			=> throw new NotSupportedException();

		#endregion
	}
}
