using System.IO;

namespace Testably.Abstractions.Tests.FileSystem.FileInfo;

[FileSystemTests]
public class ReplaceTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Replace_BackupDirectoryMissing_ShouldThrowCorrectException(
		string sourceName,
		string destinationName,
		string missingDirectory,
		string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, "some content");
		string backupPath = FileSystem.Path.Combine(missingDirectory, backupName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupPath);
		}

		await That(Act).ThrowsAFileOrDirectoryNotFoundException();
	}

	[Test]
	[AutoArguments]
	public async Task Replace_BackupDirectoryMissing_WithExistingDestination_ShouldThrowCorrectException(
		string sourceName,
		string destinationName,
		string missingDirectory,
		string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(destinationName, "destination");
		string backupPath = FileSystem.Path.Combine(missingDirectory, backupName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupPath);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147023721)
				.Because("on Windows, ReplaceFile fails with ERROR_UNABLE_TO_REMOVE_REPLACED, whose localized system message .NET uses without a path");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage(
					$"Could not find a part of the path '{FileSystem.Path.GetFullPath(backupPath)}'.")
				.Because(
					"on Unix, linking the destination to the backup fails with ENOENT and .NET names the backup when its parent is missing");
		}

		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("source");
		await That(FileSystem.File.ReadAllText(destinationName)).IsEqualTo("destination");
	}

	[Test]
	[AutoArguments]
	public async Task Replace_BackupBelowFile_ShouldThrowDirectoryNotFoundException(
		string sourceName,
		string destinationName,
		string fileName,
		string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(destinationName, "destination");
		FileSystem.File.WriteAllText(fileName, "file");
		string backupPath = FileSystem.Path.Combine(fileName, backupName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupPath);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147023721)
				.Because("on Windows, ReplaceFile fails with ERROR_UNABLE_TO_REMOVE_REPLACED, whose localized system message .NET uses without a path");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage(
					$"Could not find a part of the path '{FileSystem.Path.GetFullPath(backupPath)}'.")
				.Because("on Unix, .NET unlinks the backup first, which fails with ENOTDIR for the backup path");
		}

		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("source");
		await That(FileSystem.File.ReadAllText(destinationName)).IsEqualTo("destination");
	}

	[Test]
	[AutoArguments]
	public async Task
		Replace_DestinationAndBackupDirectoryMissing_ShouldThrowDirectoryNotFoundException(
			string sourceName,
			string missingDirectory,
			string destinationName,
			string missingBackupDirectory,
			string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		string destinationPath = FileSystem.Path.Combine(missingDirectory, destinationName);
		string backupPath = FileSystem.Path.Combine(missingBackupDirectory, backupName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationPath, backupPath);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage("Could not find a part of the path.")
				.Because(".NET does not pass a path when it maps the error of ReplaceFile");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage(
					$"Could not find a part of the path '{FileSystem.Path.GetFullPath(backupPath)}'.")
				.Because(
					"on Unix, linking the destination to the backup fails with ENOENT and .NET names the backup when its parent is missing");
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationBelowFile_ShouldThrowDirectoryNotFoundException(
		string sourceName,
		string fileName,
		string destinationName,
		string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(fileName, "file");
		string destinationPath = FileSystem.Path.Combine(fileName, destinationName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationPath, backupName);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
			.WithMessage("Could not find a part of the path.")
			.Because(
				"on Windows, .NET does not pass a path when it maps the error of ReplaceFile, and on Unix linking the destination to the backup fails with ENOTDIR and is mapped without a path");
		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("source");
		await That(FileSystem.File.Exists(backupName)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationDirectoryMissing_ShouldThrowDirectoryNotFoundException(
		string sourceName,
		string missingDirectory,
		string destinationName,
		string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, "some content");
		string destinationPath =
			FileSystem.Path.Combine(missingDirectory, destinationName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationPath, backupName);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage("Could not find a part of the path.")
				.Because(".NET does not pass a path when it maps the error of ReplaceFile");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage(
					$"Could not find a part of the path '{FileSystem.Path.GetFullPath(destinationPath)}'.")
				.Because(
					"with a backup, .NET links the destination to the backup, which fails with ENOENT for the destination whose parent is missing");
		}

		await That(FileSystem.File.Exists(backupName)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationIsDirectory_ShouldThrowUnauthorizedAccessException(
		string sourceName,
		string destinationName,
		string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, null);
		FileSystem.Directory.CreateDirectory(destinationName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupName);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationMissing_ShouldThrowFileNotFoundException(
		string sourceName,
		string destinationName,
		string backupName)
	{
		FileSystem.File.WriteAllText(sourceName, null);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupName);
		}

		await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894);
		await That(FileSystem.File.Exists(backupName)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Replace_ReadOnly_WithIgnoreMetadataError_ShouldReplaceFile(
		string sourceName,
		string destinationName,
		string backupName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);
		sut.IsReadOnly = true;

		IFileInfo result = sut.Replace(destinationName, backupName, true);

		await That(sut.Exists).IsFalse();
		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(result.FullName).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
		await That(FileSystem.File.GetAttributes(destinationName)).HasFlag(FileAttributes.ReadOnly);
		await That(FileSystem.File.Exists(backupName)).IsTrue();
		await That(FileSystem.File.ReadAllText(backupName)).IsEqualTo(destinationContents);
	}

	[Test]
	[AutoArguments]
	public async Task
		Replace_ReadOnly_WithoutIgnoreMetadataError_ShouldThrowUnauthorizedAccessException_OnWindows(
			string sourceName,
			string destinationName,
			string backupName,
			string sourceContents,
			string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);
		sut.IsReadOnly = true;

		void Act()
		{
			sut.Replace(destinationName, backupName);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
			await That(FileSystem).HasFile(sourceName).WithContent(sourceContents);
			await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
			await That(FileSystem.File.GetAttributes(destinationName))
				.DoesNotHaveFlag(FileAttributes.ReadOnly);
			await That(FileSystem.File.Exists(backupName)).IsFalse();
		}
		else
		{
			await That(Act).DoesNotThrow();
			await That(sut.Exists).IsFalse();
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
			await That(FileSystem).HasFile(backupName).WithContent(destinationContents);
		}
	}

	[Test]
	[AutoArguments(FileAttributes.Hidden, FileAttributes.System)]
	[AutoArguments(FileAttributes.System, FileAttributes.Hidden)]
	public async Task Replace_ShouldAddArchiveAttribute_OnWindows(
		FileAttributes sourceFileAttributes,
		FileAttributes destinationFileAttributes,
		string sourceName,
		string destinationName,
		string backupName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.SetAttributes(sourceName, sourceFileAttributes);
		FileAttributes expectedSourceAttributes =
			FileSystem.File.GetAttributes(sourceName);
		if (Test.RunsOnWindows)
		{
			expectedSourceAttributes |= FileAttributes.Archive;
		}

		FileSystem.File.WriteAllText(destinationName, destinationContents);
		FileSystem.File.SetAttributes(destinationName, destinationFileAttributes);
		FileAttributes expectedDestinationAttributes =
			FileSystem.File.GetAttributes(destinationName);
		if (Test.RunsOnWindows)
		{
			expectedDestinationAttributes |= FileAttributes.Archive;
		}

		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		sut.Replace(destinationName, backupName);

		if (Test.RunsOnMac)
		{
			await That(FileSystem.File.GetAttributes(destinationName))
				.IsEqualTo(expectedSourceAttributes);
		}
		else
		{
			await That(FileSystem.File.GetAttributes(destinationName))
				.IsEqualTo(expectedDestinationAttributes);
		}

		await That(FileSystem.File.GetAttributes(backupName))
			.IsEqualTo(expectedDestinationAttributes);
	}

	[Test]
	[AutoArguments]
	public async Task Replace_ShouldKeepMetadata(
		string sourceName,
		string destinationName,
		string backupName,
		string sourceContents,
		string destinationContents)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		FileSystem.File.WriteAllText(sourceName, sourceContents);
		DateTime sourceCreationTime = FileSystem.File.GetCreationTime(sourceName);
		DateTime sourceLastAccessTime = FileSystem.File.GetLastAccessTime(sourceName);
		DateTime sourceLastWriteTime = FileSystem.File.GetLastWriteTime(sourceName);
		TimeSystem.Thread.Sleep(1000);

		FileSystem.File.WriteAllText(destinationName, destinationContents);
		DateTime destinationCreationTime =
			FileSystem.File.GetCreationTime(destinationName);
		DateTime destinationLastAccessTime =
			FileSystem.File.GetLastAccessTime(destinationName);
		DateTime destinationLastWriteTime =
			FileSystem.File.GetLastWriteTime(destinationName);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);
		TimeSystem.Thread.Sleep(1000);

		sut.Replace(destinationName, backupName);

		if (Test.RunsOnWindows)
		{
			await That(FileSystem.File.GetCreationTime(destinationName))
				.IsEqualTo(destinationCreationTime);
		}
		else
		{
			await That(FileSystem.File.GetCreationTime(destinationName))
				.IsEqualTo(sourceCreationTime);
		}

		await That(FileSystem.File.GetLastAccessTime(destinationName))
			.IsEqualTo(sourceLastAccessTime);
		await That(FileSystem.File.GetLastWriteTime(destinationName))
			.IsEqualTo(sourceLastWriteTime);
		await That(FileSystem.File.GetCreationTime(backupName)).IsEqualTo(destinationCreationTime);
		await That(FileSystem.File.GetLastAccessTime(backupName))
			.IsEqualTo(destinationLastAccessTime);
		await That(FileSystem.File.GetLastWriteTime(backupName))
			.IsEqualTo(destinationLastWriteTime);
	}

	[Test]
	[AutoArguments]
	public async Task Replace_ShouldReplaceFile(
		string sourceName,
		string destinationName,
		string backupName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		IFileInfo result = sut.Replace(destinationName, backupName);

		await That(sut.Exists).IsFalse();
		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(result.FullName).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
		await That(FileSystem).HasFile(backupName).WithContent(destinationContents);
	}

	[Test]
	[AutoArguments]
	public async Task Replace_SourceDirectoryMissing_ShouldThrowFileNotFoundException(
		string missingDirectory,
		string sourceName,
		string destinationName,
		string backupName)
	{
		string sourcePath = FileSystem.Path.Combine(missingDirectory, sourceName);
		IFileInfo sut = FileSystem.FileInfo.New(sourcePath);

		void Act()
		{
			sut.Replace(destinationName, backupName);
		}

		await That(Act).ThrowsAFileOrDirectoryNotFoundException();
	}

	[Test]
	[AutoArguments]
	public async Task Replace_SourceIsDirectory_ShouldThrowUnauthorizedAccessException(
		string sourceName,
		string destinationName,
		string backupName)
	{
		Skip.IfNot(Test.RunsOnWindows, "Tests sometimes throw IOException on Linux");

		FileSystem.Directory.CreateDirectory(sourceName);
		FileSystem.File.WriteAllText(destinationName, null);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupName);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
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
	public async Task Replace_SourceLocked_ShouldThrowIOException_OnWindows(
		FileAccess fileAccess,
		FileShare fileShare,
		string sourceName,
		string destinationName,
		string backupName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			using FileSystemStream _ = FileSystem.File.Open(
				sourceName, FileMode.Open, fileAccess, fileShare);
			sut.Replace(destinationName, backupName);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147024864);
			await That(sut.Exists).IsTrue();
			await That(FileSystem).HasFile(sourceName).WithContent(sourceContents);
			await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
			await That(FileSystem.File.GetAttributes(destinationName))
				.DoesNotHaveFlag(FileAttributes.ReadOnly);
			await That(FileSystem.File.Exists(backupName)).IsFalse();
		}
		else
		{
			// https://github.com/dotnet/runtime/issues/52700
			await That(Act).DoesNotThrow();
			await That(sut.Exists).IsFalse();
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
			await That(FileSystem).HasFile(backupName).WithContent(destinationContents);
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_SourceMissing_ShouldThrowFileNotFoundException(
		string sourceName,
		string destinationName,
		string backupName)
	{
		FileSystem.File.WriteAllText(destinationName, null);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupName);
		}

		await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894);
		if (Test.RunsOnWindows)
		{
			// Behaviour on Linux/MacOS is uncertain
			await That(FileSystem.File.Exists(backupName)).IsFalse();
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_Twice_ShouldReplaceFile(
		string sourceName,
		string destinationName)
	{
		FileSystem.Initialize()
			.WithFile(sourceName).Which(f => f.HasStringContent("abc"))
			.WithFile(destinationName).Which(f => f.HasStringContent("xyz"));
		IFileInfo file1 = FileSystem.FileInfo.New(sourceName);
		IFileInfo file2 = FileSystem.FileInfo.New(destinationName);
		file2.Replace(file1.FullName, null);

		IFileInfo file3 = FileSystem.FileInfo.New(destinationName);
		FileSystem.File.WriteAllText(destinationName, "def");
		file3.Replace(file1.FullName, null);

		await That(file1).HasContent("def");
	}

	[Test]
	[AutoArguments]
	public async Task Replace_WhenFileIsReadOnly_ShouldThrowUnauthorizedAccessException_OnWindows(
		string sourceName,
		string destinationName,
		string backupName,
		string sourceContents,
		string destinationContents)
	{
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.File.WriteAllText(sourceName, sourceContents);

		FileSystem.File.WriteAllText(destinationName, destinationContents);
		FileSystem.File.SetAttributes(destinationName, FileAttributes.ReadOnly);

		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		void Act()
		{
			sut.Replace(destinationName, backupName);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
	}

	[Test]
	[AutoArguments]
	public async Task Replace_WithExistingBackupFile_ShouldIgnoreBackup(
		string sourceName,
		string destinationName,
		string backupName,
		string sourceContents,
		string destinationContents,
		string backupContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		FileSystem.File.WriteAllText(backupName, backupContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		IFileInfo result = sut.Replace(destinationName, null);

		await That(sut.Exists).IsFalse();
		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(result.FullName).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
		await That(FileSystem).HasFile(backupName).WithContent(backupContents);
	}

	[Test]
	[AutoArguments]
	public async Task Replace_WithoutBackup_ShouldReplaceFile(
		string sourceName,
		string destinationName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);
		IFileInfo sut = FileSystem.FileInfo.New(sourceName);

		IFileInfo result = sut.Replace(destinationName, null);

		await That(sut.Exists).IsFalse();
		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(result.FullName).IsEqualTo(FileSystem.Path.GetFullPath(destinationName));
		await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
	}
}
