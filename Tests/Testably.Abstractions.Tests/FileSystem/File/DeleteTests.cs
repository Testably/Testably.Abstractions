using System.IO;

namespace Testably.Abstractions.Tests.FileSystem.File;

[FileSystemTests]
public class DeleteTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Delete_MissingDirectory_ShouldThrowDirectoryNotFoundException(
		string missingDirectory, string fileName)
	{
		string filePath = FileSystem.Path.Combine(missingDirectory, fileName);

		void Act()
		{
			FileSystem.File.Delete(filePath);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893);
	}

	[Test]
	[AutoArguments]
	public async Task Delete_MissingFile_ShouldDoNothing(
		string fileName)
	{
		void Act()
		{
			FileSystem.File.Delete(fileName);
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments]
	public async Task Delete_WhenDirectory_ShouldThrowUnauthorizedAccessException(
		string fileName)
	{
		FileSystem.Directory.CreateDirectory(fileName);
		string expectedPath = FileSystem.Path.Combine(BasePath, fileName);

		void Act()
		{
			FileSystem.File.Delete(fileName);
		}

		await That(Act).Throws<UnauthorizedAccessException>()
			.WithMessage().Containing($"'{expectedPath}'").And
			.WithHResult(-2147024891);
	}

	[Test]
	[AutoArguments]
	public async Task Delete_WithOpenFile_ShouldThrowIOException_OnWindows(string filename)
	{
		FileSystem.Initialize();
		FileSystemStream openFile = FileSystem.File.OpenWrite(filename);
		openFile.Write([0], 0, 1);
		openFile.Flush();

		void Act()
		{
			FileSystem.File.Delete(filename);
			openFile.Write([0], 0, 1);
			openFile.Flush();
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>()
				.WithMessage().Containing($"{filename}'").And
				.WithHResult(-2147024864);
			await That(FileSystem.File.Exists(filename)).IsTrue();
		}
		else
		{
			await That(Act).DoesNotThrow();
			await That(FileSystem.File.Exists(filename)).IsFalse();
		}
	}

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task Delete_SymbolicLink_ShouldDeleteLinkButNotTarget(
		string path, string pathToTarget, string contents)
	{
		FileSystem.File.WriteAllText(pathToTarget, contents);
		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		FileSystem.File.Delete(path);

		await That(FileSystem.File.Exists(path)).IsFalse();
		await That(FileSystem.File.ReadAllText(pathToTarget)).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task Delete_FileBelowDirectorySymbolicLink_ShouldDeleteFileInTarget(
		string link, string targetDirectory, string fileName)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, fileName), "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);

		FileSystem.File.Delete(FileSystem.Path.Combine(link, fileName));

		await That(FileSystem.File.Exists(FileSystem.Path.Combine(targetDirectory, fileName))).IsFalse();
		await That(FileSystem.Directory.Exists(link)).IsTrue();
	}
#endif
}
