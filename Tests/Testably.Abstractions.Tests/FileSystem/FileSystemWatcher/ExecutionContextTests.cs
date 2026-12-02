using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class ExecutionContextTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	public async Task EnableRaisingEvents_WithSuppressedExecutionContextFlow_ShouldNotFlowTheExecutionContext()
	{
		const string fileName = "file";
		AsyncLocal<int> local = new();
		TaskCompletionSource<int> result = new();
		using IFileSystemWatcher watcher = FileSystem.FileSystemWatcher.New(BasePath, fileName);
		watcher.Created += (_, _) => result.TrySetResult(local.Value);

		local.Value = 42;
		using (ExecutionContext.SuppressFlow())
		{
			watcher.EnableRaisingEvents = true;
		}

		FileSystem.File.WriteAllText(fileName, null);

		await That(result.Task.Wait(ExpectSuccess, CancellationToken)).IsTrue();
		await That(result.Task.Result).IsEqualTo(0);
	}
}
