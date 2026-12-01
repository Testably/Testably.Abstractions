using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class HandlerExceptionTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	public async Task ThrowingEventHandler_OnLinux_ShouldRaiseErrorAndStopWatching()
	{
		Skip.IfNot(Test.RunsOnLinux,
			"On Windows and macOS the real watcher crashes the process when an event handler throws, " +
			"which is the correct behavior but cannot be replicated in a test");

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
