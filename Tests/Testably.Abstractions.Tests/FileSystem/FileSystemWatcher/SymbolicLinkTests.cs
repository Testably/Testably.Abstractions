// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from the System.IO.FileSystemWatcher tests in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/tests) to run against the Testably file systems.

#if FEATURE_FILESYSTEM_LINK
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

[FileSystemTests]
public class SymbolicLinkTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task New_SymbolicLinkToFile_ShouldThrowArgumentException(
		string target, string link)
	{
		FileSystem.File.WriteAllText(target, null);
		FileSystem.File.CreateSymbolicLink(link, target);

		void Act()
		{
			_ = FileSystem.FileSystemWatcher.New(link);
		}

		await That(Act).Throws<ArgumentException>().WithHResult(-2147024809);
	}

	[Test]
	[AutoArguments]
	public async Task Path_OfDirectorySymbolicLink_ShouldNotBeResolved(
		string target, string link)
	{
		FileSystem.Directory.CreateDirectory(target);
		FileSystem.Directory.CreateSymbolicLink(link, target);

		using IFileSystemWatcher sut = FileSystem.FileSystemWatcher.New(link);

		await That(sut.Path).IsEqualTo(link);
	}
}
#endif
