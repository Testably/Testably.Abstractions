#if FEATURE_FILESYSTEM_LINK
using System.IO;

namespace Testably.Abstractions.Tests.FileSystem.File;

[FileSystemTests]
public class CreateSymbolicLinkTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task CreateSymbolicLink_ShouldCreateSymbolicLink(
		string path, string pathToTarget)
	{
		FileSystem.File.WriteAllText(pathToTarget, null);

		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		await That(FileSystem.File.GetAttributes(path))
			.HasFlag(FileAttributes.ReparsePoint);
	}

	[Test]
	[AutoArguments]
	public async Task CreateSymbolicLink_BelowDirectorySymbolicLinkToFile_ShouldThrowDirectoryNotFoundException(
		string link, string targetFile, string fileName, string pathToTarget)
	{
		FileSystem.File.WriteAllText(targetFile, "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetFile);
		string path = FileSystem.Path.Combine(link, fileName);

		void Act()
		{
			FileSystem.File.CreateSymbolicLink(path, pathToTarget);
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithMessage().Containing($"'{path}'").And
			.WithHResult(-2147024893);
		await That(FileSystem.File.ReadAllText(targetFile)).IsEqualTo("foo");
	}

	[Test]
	[AutoArguments]
	public async Task CreateSymbolicLink_SourceFileAlreadyExists_ShouldThrowIOException(
		string path, string pathToTarget)
	{
		FileSystem.File.WriteAllText(pathToTarget, null);
		FileSystem.File.WriteAllText(path, "foo");

		void Act()
		{
			FileSystem.File.CreateSymbolicLink(path, pathToTarget);
		}

		await That(Act).Throws<IOException>()
			.WithMessage().Containing($"'{path}'").And
			.WithHResult(Test.RunsOnWindows ? -2147024713 : 17);
	}

	[Test]
	[AutoArguments]
	public async Task CreateSymbolicLink_TargetFileMissing_ShouldNotThrowException(
		string path, string pathToTarget)
	{
		void Act()
		{
			FileSystem.File.CreateSymbolicLink(path, pathToTarget);
		}

		await That(Act).DoesNotThrow();
	}
}
#endif
