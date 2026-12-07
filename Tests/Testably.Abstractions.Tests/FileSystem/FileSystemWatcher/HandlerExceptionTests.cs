using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class HandlerExceptionTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	public async Task ThrowingEventHandler_OnWindowsAndMac_ShouldCrashTheProcess()
	{
		Skip.If(true,
			"Expected to crash the process, which also ends the test run, so it can only be checked by running it manually");
		Skip.If(Test.RunsOnLinux, "On Linux the watcher raises the Error event instead");

		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, _) => throw new InvalidOperationException("thrown by the Created handler");
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText("a.txt", "foo");
		await Task.Delay(ExpectSuccess, CancellationToken);

		Fail.Test("The process should have crashed because the Created handler threw");
	}

	[Test]
	public async Task ThrowingErrorHandler_OnLinuxBeforeNet11_ShouldCrashTheProcess()
	{
		Skip.If(true,
			"Expected to crash the process, which also ends the test run, so it can only be checked by running it manually");
		Skip.IfNot(Test.RunsOnLinux, "On Windows and macOS the throwing Created handler already crashes the process");
#if FEATURE_FILESYSTEMWATCHER_LINUX_IGNORES_ERROR_HANDLER_EXCEPTION
		Skip.If(true, "Since .NET 11 the exception from the Error handler is ignored");
#endif

		FileSystem.Initialize();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, _) => throw new InvalidOperationException("thrown by the Created handler");
		fileSystemWatcher.Error += (_, _) => throw new InvalidOperationException("thrown by the Error handler");
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText("a.txt", "foo");
		await Task.Delay(ExpectSuccess, CancellationToken);

		Fail.Test("The process should have crashed because the Error handler threw");
	}

	[Test]
	public async Task ThrowingErrorHandler_OnLinuxSinceNet11_ShouldIgnoreTheException()
	{
		Skip.IfNot(Test.RunsOnLinux, "On Windows and macOS the throwing Created handler crashes the process");
#if !FEATURE_FILESYSTEMWATCHER_LINUX_IGNORES_ERROR_HANDLER_EXCEPTION
		Skip.If(true, "Before .NET 11 the exception from the Error handler crashes the process");
#endif

		FileSystem.Initialize();
		int errorCount = 0;
		using ManualResetEventSlim errorRaised = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, _) => throw new InvalidOperationException("thrown by the Created handler");
		fileSystemWatcher.Error += (_, _) =>
		{
			Interlocked.Increment(ref errorCount);
			try
			{
				errorRaised.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}

			throw new InvalidOperationException("thrown by the Error handler");
		};
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText("a.txt", "foo");

		await That(errorRaised.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		Thread.Sleep(ExpectTimeout);
		await That(Volatile.Read(ref errorCount)).IsEqualTo(1)
			.Because("the exception from the Error handler is not raised again and does not crash the process");
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();
	}

	[Test]
	public async Task ThrowingEventHandler_OnLinux_ShouldRaiseErrorAndStopWatching()
	{
		Skip.IfNot(Test.RunsOnLinux, "On Windows and macOS the throwing Created handler crashes the process");

		FileSystem.Initialize();
		InvalidOperationException thrown = new("thrown by the Created handler");
		int createdCount = 0;
		Exception? error = null;
		using ManualResetEventSlim errorRaised = new();
		using IFileSystemWatcher fileSystemWatcher = FileSystem.FileSystemWatcher.New(BasePath);
		fileSystemWatcher.Created += (_, _) =>
		{
			Interlocked.Increment(ref createdCount);
			throw thrown;
		};
		fileSystemWatcher.Error += (_, e) =>
		{
			error = e.GetException();
			try
			{
				errorRaised.Set();
			}
			catch (ObjectDisposedException)
			{
				// Ignore any ObjectDisposedException
			}
		};
		fileSystemWatcher.EnableRaisingEvents = true;

		FileSystem.File.WriteAllText("a.txt", "foo");

		await That(errorRaised.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(error).IsSameAs(thrown);
		await That(fileSystemWatcher.EnableRaisingEvents).IsTrue();

		FileSystem.File.WriteAllText("b.txt", "foo");
		Thread.Sleep(ExpectTimeout);

		await That(Volatile.Read(ref createdCount)).IsEqualTo(1)
			.Because("the watcher stopped watching after the handler threw");
	}
}
