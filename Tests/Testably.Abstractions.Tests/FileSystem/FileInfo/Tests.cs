using System.IO;
using Testably.Abstractions.Testing.Initializer;

namespace Testably.Abstractions.Tests.FileSystem.FileInfo;

[FileSystemTests]
public class Tests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Attributes_WhenFileIsMissing_SetterShouldThrowFileNotFoundException(
		string path)
	{
		IFileInfo sut = FileSystem.FileInfo.New(path);

		void Act()
		{
			sut.Attributes = FileAttributes.ReadOnly;
		}

		await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894);
	}

	[Test]
	[AutoArguments]
	public async Task Attributes_WhenFileIsMissing_ShouldReturnMinusOne(string path)
	{
		FileAttributes expected = (FileAttributes)(-1);
		IFileInfo sut = FileSystem.FileInfo.New(path);

		await That(sut.Attributes).IsEqualTo(expected);
	}

	[Test]
	public async Task Directory_ShouldReturnParentDirectory()
	{
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithASubdirectory().Initialized(s => s
					.WithAFile());
		IFileInfo? file = initialized[1] as IFileInfo;

		await That(file?.Directory).IsNotNull();
		await That(file!.Directory!.FullName).IsEqualTo(initialized[0].FullName);
	}

	[Test]
	public async Task DirectoryName_InRoot_ShouldReturnRoot()
	{
		string root = FileSystem.Path.GetPathRoot(FileSystem.Directory.GetCurrentDirectory())!;
		IFileInfo sut = FileSystem.FileInfo.New(FileSystem.Path.Combine(root, "a.txt"));

		await That(sut.DirectoryName).IsEqualTo(root);
		await That(sut.Directory?.FullName).IsEqualTo(root);
	}

	[Test]
	public async Task DirectoryName_OfRoot_ShouldBeNull()
	{
		string root = FileSystem.Path.GetPathRoot(FileSystem.Directory.GetCurrentDirectory())!;
		IFileInfo sut = FileSystem.FileInfo.New(root);

		await That(sut.DirectoryName).IsNull();
		await That(sut.Directory).IsNull();
	}

	[Test]
	[Arguments("foo/bar.txt")]
	[Arguments("foo/bar/baz.txt")]
	[Arguments("../bar.txt")]
	public async Task DirectoryName_ShouldBeFullNameOfDirectory(string path)
	{
		IFileInfo sut = FileSystem.FileInfo.New(path);

		await That(sut.DirectoryName).IsEqualTo(sut.Directory?.FullName);
		await That(sut.DirectoryName).IsEqualTo(FileSystem.Path.GetDirectoryName(sut.FullName));
	}

	[Test]
	public async Task DirectoryName_ShouldReturnNameOfParentDirectory()
	{
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithASubdirectory().Initialized(s => s
					.WithAFile());
		IFileInfo? file = initialized[1] as IFileInfo;

		await That(file).IsNotNull();
		await That(file!.DirectoryName).IsEqualTo(initialized[0].FullName);
	}

	[Test]
	[Arguments("foo", "")]
	[Arguments("foo.txt", ".txt")]
	[Arguments("foo.bar.txt", ".txt")]
	public async Task Extension_ShouldReturnExpectedValue(string fileName, string expectedValue)
	{
		IFileInfo sut = FileSystem.FileInfo.New(fileName);

		await That(sut.Extension).IsEqualTo(expectedValue);
	}

	[Test]
	public async Task Extension_WithTrailingDot_ShouldReturnExpectedValue()
	{
		IFileInfo sut = FileSystem.FileInfo.New("foo.");

		if (Test.RunsOnWindows)
		{
			await That(sut.Extension).IsEqualTo("");
		}
		else
		{
			await That(sut.Extension).IsEqualTo(".");
		}
	}

	[Test]
	[AutoArguments]
	public async Task IsReadOnly_MissingFile_ShouldBeTrue(string path)
	{
		IFileInfo fileInfo = FileSystem.FileInfo.New(path);

		await That(fileInfo.IsReadOnly).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task IsReadOnly_SetToFalse_ShouldRemoveReadOnlyAttribute(string path)
	{
		FileSystem.File.WriteAllText(path, null);
		IFileInfo fileInfo = FileSystem.FileInfo.New(path);
		fileInfo.Attributes = FileAttributes.ReadOnly;

		fileInfo.IsReadOnly = false;

		await That(fileInfo.IsReadOnly).IsFalse();
		await That(fileInfo.Attributes).IsEqualTo(FileAttributes.Normal);
	}

	[Test]
	[AutoArguments]
	public async Task IsReadOnly_SetToTrue_ShouldAddReadOnlyAttribute(string path)
	{
		FileSystem.File.WriteAllText(path, null);
		IFileInfo fileInfo = FileSystem.FileInfo.New(path);

		fileInfo.IsReadOnly = true;

		await That(fileInfo.IsReadOnly).IsTrue();
		await That(fileInfo).HasAttribute(FileAttributes.ReadOnly);

		fileInfo.IsReadOnly = true;

		await That(fileInfo.IsReadOnly).IsTrue();
		await That(fileInfo).HasAttribute(FileAttributes.ReadOnly);

		fileInfo.IsReadOnly = false;

		await That(fileInfo.IsReadOnly).IsFalse();
		await That(fileInfo).DoesNotHaveAttribute(FileAttributes.ReadOnly);
	}

	[Test]
	[AutoArguments]
	public async Task IsReadOnly_ShouldChangeWhenSettingReadOnlyAttribute(string path)
	{
		FileSystem.File.WriteAllText(path, null);
		IFileInfo fileInfo = FileSystem.FileInfo.New(path);

		fileInfo.Attributes = FileAttributes.ReadOnly | FileAttributes.Encrypted;

		await That(fileInfo.IsReadOnly).IsTrue();
		await That(fileInfo).HasAttribute(FileAttributes.ReadOnly);
	}

	[Test]
	[AutoArguments]
	public async Task IsReadOnly_ShouldInitializeToReadOnlyAttribute(string path)
	{
		FileSystem.File.WriteAllText(path, null);
		IFileInfo fileInfo = FileSystem.FileInfo.New(path);

		await That(fileInfo.IsReadOnly).IsFalse();
		await That(fileInfo).DoesNotHaveAttribute(FileAttributes.ReadOnly);
	}

	[Test]
	[Arguments("/foo")]
	[Arguments("./foo")]
	[Arguments("foo")]
	public async Task ToString_ShouldReturnProvidedPath(string path)
	{
		IFileInfo fileInfo = FileSystem.FileInfo.New(path);

		string? result = fileInfo.ToString();

		await That(result).IsEqualTo(path);
	}

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task New_BelowDirectorySymbolicLink_ShouldReportPathBelowLinkAndStateOfTarget(
		string link, string targetDirectory, string fileName)
	{
		DateTime lastWriteTime = new(2020, 1, 2, 3, 4, 5, DateTimeKind.Local);
		FileSystem.Directory.CreateDirectory(targetDirectory);
		string targetFile = FileSystem.Path.Combine(targetDirectory, fileName);
		FileSystem.File.WriteAllText(targetFile, "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);
		string path = FileSystem.Path.Combine(link, fileName);

		IFileInfo result = FileSystem.FileInfo.New(path);
		result.LastWriteTime = lastWriteTime;
		result.Refresh();

		await That(result.Exists).IsTrue();
		await That(result.FullName).IsEqualTo(FileSystem.Path.GetFullPath(path));
		await That(result.DirectoryName).IsEqualTo(FileSystem.Path.GetFullPath(link));
		await That(result.Length).IsEqualTo(3);
		await That(result.LinkTarget).IsNull();
		await That(FileSystem.File.GetLastWriteTime(targetFile)).IsEqualTo(lastWriteTime);
	}
#endif
}
