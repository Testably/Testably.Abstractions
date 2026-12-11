using System.IO;

namespace Testably.Abstractions.Tests.FileSystem.DirectoryInfo;

[FileSystemTests]
public class CreateSubdirectoryTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task CreateSubdirectory_FileWithSameNameAlreadyExists_ShouldThrowIOException(
		string name)
	{
		FileSystem.File.WriteAllText(name, "");
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(".");

		void Act()
		{
			sut.CreateSubdirectory(name);
		}

		await That(Act).Throws<IOException>().WithHResult(Test.RunsOnWindows ? -2147024713 : 17);
		await That(FileSystem.Directory.Exists(name)).IsFalse();
	}

	[Test]
	[AutoArguments("sub")]
	[AutoArguments("sub/deeper")]
	public async Task CreateSubdirectory_FileInPath_ShouldThrow(string subdirectory, string fileName)
	{
		FileSystem.File.WriteAllText(fileName, "");
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(fileName);
		string expectedPath = FileSystem.Path.GetFullPath(FileSystem.Path.Combine(fileName, subdirectory));

		void Act()
		{
			sut.CreateSubdirectory(subdirectory);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).ThrowsExactly<IOException>()
				.WithHResult(-2147024713).And
				.WithMessage(Test.IsNetFramework
					? $"Cannot create \"{sut.FullName}\" because a file or directory with the same name already exists."
					: $"Cannot create '{sut.FullName}' because a file or directory with the same name already exists.")
				.Because(
					"Windows tries to create the path of the file as a directory and reports the file that already exists there, which .NET Framework quotes with double quotes");
		}
		else
		{
			await That(Act).ThrowsExactly<DirectoryNotFoundException>()
				.WithHResult(-2147024893).And
				.WithMessage($"Could not find a part of the path '{expectedPath}'.")
				.Because("mkdir of the requested path fails with ENOTDIR");
		}

		await That(FileSystem.File.Exists(fileName)).IsTrue();
		await That(FileSystem.Directory.GetFileSystemEntries(".", "*", SearchOption.AllDirectories))
			.HasCount(1).Because("no directory is created below the file");
	}

	[Test]
	[AutoArguments]
	public async Task CreateSubdirectory_MissingParent_ShouldCreateDirectory(
		string path, string subdirectory)
	{
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(path);
		await That(sut.Exists).IsFalse();
		IDirectoryInfo result = sut.CreateSubdirectory(subdirectory);

		await That(sut.Exists).IsFalse();
		await That(FileSystem.Directory.Exists(sut.FullName)).IsTrue();
		await That(result.Exists).IsTrue();
		await That(FileSystem.Directory.Exists(result.FullName)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task CreateSubdirectory_ShouldCreateDirectory(string path, string subdirectory)
	{
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(path);
		sut.Create();
		IDirectoryInfo result = sut.CreateSubdirectory(subdirectory);

		await That(sut.Exists).IsTrue();
		await That(FileSystem.Directory.Exists(sut.FullName)).IsTrue();
		await That(result.Exists).IsTrue();
		await That(FileSystem.Directory.Exists(result.FullName)).IsTrue();
	}
}
