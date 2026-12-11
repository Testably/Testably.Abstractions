using System.IO;

namespace Testably.Abstractions.Tests.FileSystem.FileInfo;

[FileSystemTests]
public class MoveToTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task MoveTo_DestinationExists_ShouldThrowIOException_AndNotMoveFile(
		string sourceName,
		string destinationName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(destinationName);
		}

		await That(Act).Throws<IOException>().WithHResult(Test.RunsOnWindows ? -2147024713 : 17);

		await That(sut.Exists).IsTrue();
		await That(FileSystem).HasFile(sourceName).WithContent(sourceContents);
		await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
	}

#if FEATURE_FILE_MOVETO_OVERWRITE
	[Test]
	[AutoArguments]
	public async Task MoveTo_DestinationExists_WithOverwrite_ShouldOverwriteDestination(
		string sourceName,
		string destinationName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		sut.MoveTo(destinationName, true);

		await That(sut.Exists).IsTrue();
		await That(sut.ToString()).IsEqualTo(destinationName);
		await That(sut.FullName).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task MoveTo_Itself_ShouldDoNothing(
		string sourceName,
		string contents)
	{
		FileSystem.File.WriteAllText(sourceName, contents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(sourceName);
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_Itself_SourceMissing_ShouldThrowFileNotFoundException(
		string sourceName)
	{
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(sourceName);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithHResult(-2147024894)
			.AndIf(!Test.IsNetFramework,
				x => x.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(sourceName)}'"));
		await That(FileSystem.File.Exists(sourceName)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task
		MoveTo_MissingDestinationDirectory_ShouldThrowDirectoryNotFoundException_AndNotMoveFile(
			string sourceName,
			string missingDirectory,
			string destinationName,
			string sourceContents)
	{
		string destinationPath =
			FileSystem.Path.Combine(missingDirectory, destinationName);
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(destinationPath);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893);

		await That(sut.Exists).IsTrue();
		await That(FileSystem).HasFile(sourceName).WithContent(sourceContents);
		await That(FileSystem.File.Exists(destinationName)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_ReadOnly_ShouldMoveFile(
		string sourceName, string destinationName, string contents)
	{
		FileSystem.File.WriteAllText(sourceName, contents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);
		sut.IsReadOnly = true;

		sut.MoveTo(destinationName);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WithContent(contents);
		await That(FileSystem.File.GetAttributes(destinationName)).HasFlag(FileAttributes.ReadOnly);
	}

	[Test]
	[AutoArguments(FileAttributes.ReadOnly)]
	[AutoArguments(FileAttributes.System)]
	public async Task MoveTo_ShouldAddArchiveAttribute_OnWindows(
		FileAttributes fileAttributes,
		string sourceName,
		string destinationName,
		string contents)
	{
		FileSystem.File.WriteAllText(sourceName, contents);
		FileSystem.File.SetAttributes(sourceName, fileAttributes);
		FileAttributes expectedAttributes = FileSystem.File.GetAttributes(sourceName);
		if (Test.RunsOnWindows)
		{
			expectedAttributes |= FileAttributes.Archive;
		}

		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		sut.MoveTo(destinationName);

		await That(FileSystem.File.GetAttributes(destinationName)).IsEqualTo(expectedAttributes);
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_ShouldKeepMetadata(
		string sourceName,
		string destinationName,
		string contents)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.File.WriteAllText(sourceName, contents);
		DateTime sourceCreationTime = FileSystem.File.GetCreationTime(sourceName);
		DateTime sourceLastAccessTime = FileSystem.File.GetLastAccessTime(sourceName);
		DateTime sourceLastWriteTime = FileSystem.File.GetLastWriteTime(sourceName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		TimeSystem.Thread.Sleep(1000);

		sut.MoveTo(destinationName);

		await That(FileSystem.File.GetCreationTime(destinationName)).IsEqualTo(sourceCreationTime);
		await That(FileSystem.File.GetLastAccessTime(destinationName))
			.IsEqualTo(sourceLastAccessTime);
		await That(FileSystem.File.GetLastWriteTime(destinationName))
			.IsEqualTo(sourceLastWriteTime);
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_ShouldResetCachedState(string sourceName, string destinationName)
	{
		FileSystem.File.WriteAllText(sourceName, "abc");
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);
		await That(sut.Length).IsEqualTo(3);
		FileSystem.File.WriteAllText(sourceName, "abcdefghij");

		sut.MoveTo(destinationName);

		await That(sut.Length).IsEqualTo(10);
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_ShouldMoveFileWithContent(
		string sourceName, string destinationName, string contents)
	{
		FileSystem.File.WriteAllText(sourceName, contents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		sut.MoveTo(destinationName);

		await That(sut.FullName).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(sut.Exists).IsTrue();
		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WithContent(contents);
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_ShouldNotAdjustTimes(string source, string destination)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.File.WriteAllText(source, "foo");
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);
		IFileInfo sut = FileSystem.FileInfo.New(source);
		DateTime expectedCreationTime = sut.CreationTime;
		DateTime expectedLastAccessTime = sut.LastAccessTime;
		DateTime expectedLastWriteTime = sut.LastWriteTime;

		sut.MoveTo(destination);

		DateTime creationTime = FileSystem.File.GetCreationTime(destination);
		DateTime lastAccessTime = FileSystem.File.GetLastAccessTime(destination);
		DateTime lastWriteTime = FileSystem.File.GetLastWriteTime(destination);

		await That(sut.CreationTime).IsEqualTo(expectedCreationTime);
		await That(sut.LastAccessTime).IsEqualTo(expectedLastAccessTime);
		await That(sut.LastWriteTime).IsEqualTo(expectedLastWriteTime);
		await That(creationTime).IsEqualTo(expectedCreationTime);
		await That(lastAccessTime).IsEqualTo(expectedLastAccessTime);
		await That(lastWriteTime).IsEqualTo(expectedLastWriteTime);
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_SourceIsDirectory_DestinationExists_ShouldThrow(
		string sourceName,
		string destinationName,
		string destinationContents)
	{
		FileSystem.Directory.CreateDirectory(sourceName);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(destinationName);
		}

		if (Test.IsNetFramework)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147024713);
		}
		else
		{
			await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894);
		}

		await That(FileSystem.Directory.Exists(sourceName)).IsTrue();
		await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
	}

#if FEATURE_FILE_MOVETO_OVERWRITE
	[Test]
	[AutoArguments]
	public async Task
		MoveTo_SourceIsDirectory_DestinationExists_WithOverwrite_ShouldThrowFileNotFoundException(
			string sourceName,
			string destinationName,
			string destinationContents)
	{
		FileSystem.Directory.CreateDirectory(sourceName);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(destinationName, true);
		}

		await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894);
		await That(FileSystem.Directory.Exists(sourceName)).IsTrue();
		await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task MoveTo_SourceIsDirectory_Itself_ShouldDoNothing_OnNetFramework(
		string sourceName)
	{
		Skip.IfNot(Test.IsNetFramework,
			"On .NET Core, FileInfo.MoveTo checks that the source is a file");

		FileSystem.Directory.CreateDirectory(sourceName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(sourceName);
		}

		await That(Act).DoesNotThrow();
		await That(FileSystem.Directory.Exists(sourceName)).IsTrue();
	}

	[Test]
	[AutoArguments(false)]
	[AutoArguments(true)]
	public async Task MoveTo_SourceIsDirectory_ShouldMoveDirectory_OnNetFramework(
		bool withFileInSource,
		string sourceName,
		string destinationName,
		string fileName)
	{
		Skip.IfNot(Test.IsNetFramework,
			"On .NET Core, FileInfo.MoveTo checks that the source is a file");

		FileSystem.Directory.CreateDirectory(sourceName);
		if (withFileInSource)
		{
			FileSystem.File.WriteAllText(FileSystem.Path.Combine(sourceName, fileName), "foo");
		}

		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		sut.MoveTo(destinationName);

		await That(sut.FullName).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(sut.Exists).IsFalse().Because("the moved entry is a directory, not a file");
		await That(FileSystem.Directory.Exists(sourceName)).IsFalse();
		await That(FileSystem.Directory.Exists(destinationName)).IsTrue();
		await That(FileSystem.File.Exists(FileSystem.Path.Combine(destinationName, fileName)))
			.IsEqualTo(withFileInSource);
	}

	[Test]
	[AutoArguments(false)]
	[AutoArguments(true)]
	public async Task MoveTo_SourceIsDirectory_ShouldThrowFileNotFoundException(
		bool withFileInSource,
		string sourceName,
		string destinationName,
		string fileName)
	{
		Skip.If(Test.IsNetFramework,
			"On .NET Framework, FileInfo.MoveTo does not check that the source is a file");

		FileSystem.Directory.CreateDirectory(sourceName);
		string filePath = FileSystem.Path.Combine(sourceName, fileName);
		if (withFileInSource)
		{
			FileSystem.File.WriteAllText(filePath, "foo");
		}

		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(destinationName);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(sourceName)}'").And
			.WithHResult(-2147024894);
		await That(sut.FullName).IsEqualTo(FileSystem.Path.GetFullPath(sourceName));
		await That(FileSystem.Directory.Exists(sourceName)).IsTrue();
		await That(FileSystem.File.Exists(filePath)).IsEqualTo(withFileInSource);
		await That(FileSystem.Directory.Exists(destinationName)).IsFalse();
		await That(FileSystem.File.Exists(destinationName)).IsFalse();
	}

	[Test]
	[AutoArguments(FileAccess.Read, FileShare.None)]
	[AutoArguments(FileAccess.Read, FileShare.Read)]
	[AutoArguments(FileAccess.Read, FileShare.ReadWrite)]
	[AutoArguments(FileAccess.Read, FileShare.Write)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.None)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.Read)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.ReadWrite)]
	[AutoArguments(FileAccess.ReadWrite, FileShare.Write)]
	[AutoArguments(FileAccess.Write, FileShare.None)]
	[AutoArguments(FileAccess.Write, FileShare.Read)]
	[AutoArguments(FileAccess.Write, FileShare.ReadWrite)]
	[AutoArguments(FileAccess.Write, FileShare.Write)]
	public async Task MoveTo_SourceLocked_ShouldThrowIOException(
		FileAccess fileAccess,
		FileShare fileShare,
		string sourceName,
		string destinationName)
	{
		FileSystem.File.WriteAllText(sourceName, null);
		using FileSystemStream stream = FileSystem.File.Open(
			sourceName, FileMode.Open, fileAccess, fileShare);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(destinationName);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147024864);
			await That(FileSystem.File.Exists(sourceName)).IsTrue();
			await That(FileSystem.File.Exists(destinationName)).IsFalse();
		}
		else
		{
			await That(Act).DoesNotThrow();
			// https://github.com/dotnet/runtime/issues/52700
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem.File.Exists(destinationName)).IsTrue();
		}
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_SourceMissing_ShouldThrowFileNotFoundException(
		string sourceName,
		string destinationName)
	{
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.MoveTo(destinationName);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithHResult(-2147024894)
			.AndIf(!Test.IsNetFramework,
				x => x.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(sourceName)}'"));
		await That(FileSystem.File.Exists(destinationName)).IsFalse();
	}
}
