// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class ExecutionContextFlowTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	public async Task EnableRaisingEvents_ShouldFlowTheExecutionContextDependingOnFramework()
	{
		const string fileName = "file";
		AsyncLocal<int> local = new();
		TaskCompletionSource<int> result1 = new();
		TaskCompletionSource<int> result2 = new();
		using IFileSystemWatcher watcher1 = FileSystem.FileSystemWatcher.New(BasePath, fileName);
		using IFileSystemWatcher watcher2 = FileSystem.FileSystemWatcher.New(BasePath, fileName);
		watcher1.Created += (_, _) => result1.TrySetResult(local.Value);
		watcher2.Created += (_, _) => result2.TrySetResult(local.Value);

		local.Value = 42;
		watcher1.EnableRaisingEvents = true;
		local.Value = 84;
		watcher2.EnableRaisingEvents = true;
		local.Value = 168;
		FileSystem.File.WriteAllText(fileName, null);

		await That(Task.WaitAll([result1.Task, result2.Task], ExpectSuccess, CancellationToken)).IsTrue();
		await That(result1.Task.Result).IsEqualTo(Test.IsNetFramework ? 0 : 42)
			.Because(".NET Framework does not flow the execution context to the handlers");
		await That(result2.Task.Result).IsEqualTo(Test.IsNetFramework ? 0 : 84);
	}
}
