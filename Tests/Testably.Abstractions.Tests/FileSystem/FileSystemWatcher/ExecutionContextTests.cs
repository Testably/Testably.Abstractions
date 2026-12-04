// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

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
