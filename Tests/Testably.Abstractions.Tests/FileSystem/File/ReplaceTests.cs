using System.IO;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.File;

[FileSystemTests]
public class ReplaceTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Replace_BackupBelowFile_ShouldThrowDirectoryNotFoundException(
		string sourceName,
		string destinationName,
		string fileName,
		string backupName,
		bool ignoreMetadataErrors)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(destinationName, "destination");
		FileSystem.File.WriteAllText(fileName, "file");
		string backupPath = FileSystem.Path.Combine(fileName, backupName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupPath, ignoreMetadataErrors);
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
		Replace_BackupDirectoryMissing_WithIgnoreMetadataErrors_ShouldThrowCorrectException(
			string sourceName,
			string destinationName,
			string missingDirectory,
			string backupName,
			bool ignoreMetadataErrors)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(destinationName, "destination");
		string backupPath = FileSystem.Path.Combine(missingDirectory, backupName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupPath, ignoreMetadataErrors);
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
		await That(FileSystem.Directory.Exists(missingDirectory)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Replace_BackupNestedBelowFile_ShouldThrowCorrectException(
		string sourceName,
		string destinationName,
		string fileName,
		string subdirectoryName,
		string backupName,
		bool ignoreMetadataErrors)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(destinationName, "destination");
		FileSystem.File.WriteAllText(fileName, "file");
		string backupPath = FileSystem.Path.Combine(fileName, subdirectoryName, backupName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupPath, ignoreMetadataErrors);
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
		await That(FileSystem.File.ReadAllText(fileName)).IsEqualTo("file");
	}

	[Test]
	[AutoArguments]
	public async Task Replace_CaseOnlyChange_ShouldThrowIOException(
		string name, string contents)
	{
		string sourceName = name.ToLowerInvariant();
		string destinationName = name.ToUpperInvariant();
		FileSystem.File.WriteAllText(sourceName, contents);
		FileSystem.File.WriteAllText(destinationName, "other-content");

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, null);
		}

		if (Test.RunsOnLinux)
		{
			await That(Act).DoesNotThrow();
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem.File.Exists(destinationName)).IsTrue();
		}
		else if (Test.RunsOnMac)
		{
			await That(Act).Throws<IOException>()
				.WithHResult(-2146232800).And
				.WithMessage(
					$"The source '{FileSystem.Path.GetFullPath(sourceName)}' and destination '{FileSystem.Path.GetFullPath(destinationName)}' are the same file")
				.AsPrefix();
		}
		else
		{
			await That(Act).Throws<IOException>()
				.WithHResult(-2147024864).And
				.WithMessage("The process cannot access the file").AsPrefix();
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationAndBackupBelowFile_ShouldThrowDirectoryNotFoundException(
		string sourceName,
		string fileName,
		string destinationName,
		string backupName,
		bool ignoreMetadataErrors)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(fileName, "file");
		string destinationPath = FileSystem.Path.Combine(fileName, destinationName);
		string backupPath = FileSystem.Path.Combine(fileName, backupName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationPath, backupPath, ignoreMetadataErrors);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage("Could not find a part of the path.")
				.Because("on Windows, .NET does not pass a path when it maps the error of ReplaceFile");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage(
					$"Could not find a part of the path '{FileSystem.Path.GetFullPath(backupPath)}'.")
				.Because("on Unix, .NET unlinks the backup before it touches the destination");
		}

		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("source");
	}

	[Test]
	[AutoArguments]
	public async Task
		Replace_DestinationAndBackupDirectoryMissing_WithIgnoreMetadataErrors_ShouldThrowDirectoryNotFoundException(
			string sourceName,
			string missingDirectory,
			string destinationName,
			string missingBackupDirectory,
			string backupName,
			bool ignoreMetadataErrors)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		string destinationPath = FileSystem.Path.Combine(missingDirectory, destinationName);
		string backupPath = FileSystem.Path.Combine(missingBackupDirectory, backupName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationPath, backupPath, ignoreMetadataErrors);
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
		string destinationName)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(fileName, "file");
		string destinationPath = FileSystem.Path.Combine(fileName, destinationName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationPath, null);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
			.WithMessage("Could not find a part of the path.")
			.Because(
				"on Windows, .NET does not pass a path when it maps the error of ReplaceFile, and on Unix the final rename fails with ENOTDIR and is mapped without a path");
		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("source");
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationDirectoryDoesNotExist_ShouldThrowCorrectException(
		string source)
	{
		FileSystem.Initialize()
			.WithFile(source);
		string destination = FileTestHelper.RootDrive(Test, "not-existing/path/foo.txt");

		void Act()
		{
			FileSystem.File.Replace(source, destination, null);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage("Could not find a part of the path.")
				.Because(".NET does not pass a path when it maps the error of ReplaceFile");
		}
		else
		{
			await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894).And
				.WithMessage("Unable to find the specified file.")
				.Because("without a backup, .NET maps ENOENT from the stat of the destination with the backup path, which is null");
		}
	}

	[Test]
	[AutoArguments]
	public async Task
		Replace_DestinationDirectoryDoesNotExist_WithIgnoreMetadataErrors_ShouldThrowCorrectException(
			string source, bool ignoreMetadataErrors)
	{
		FileSystem.Initialize()
			.WithFile(source);
		string destination = FileTestHelper.RootDrive(Test, "not-existing/path/foo.txt");

		void Act()
		{
			FileSystem.File.Replace(source, destination, null, ignoreMetadataErrors);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage("Could not find a part of the path.")
				.Because(".NET does not pass a path when it maps the error of ReplaceFile");
		}
		else
		{
			await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894).And
				.WithMessage("Unable to find the specified file.")
				.Because("without a backup, .NET maps ENOENT from the stat of the destination with the backup path, which is null");
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationNestedBelowFile_ShouldThrowDirectoryNotFoundException(
		string sourceName,
		string fileName,
		string subdirectoryName,
		string destinationName)
	{
		FileSystem.File.WriteAllText(sourceName, "source");
		FileSystem.File.WriteAllText(fileName, "file");
		string destinationPath =
			FileSystem.Path.Combine(fileName, subdirectoryName, destinationName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationPath, null);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
			.WithMessage("Could not find a part of the path.")
			.Because(
				"on Windows, .NET does not pass a path when it maps the error of ReplaceFile, and on Unix the stat of the destination fails with ENOTDIR instead of ENOENT, so the final rename fails without a path");
		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("source");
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

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupName);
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

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupName);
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
		FileSystem.File.SetAttributes(sourceName, FileAttributes.ReadOnly);

		FileSystem.File.Replace(sourceName, destinationName, backupName, true);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
		await That(FileSystem.File.GetAttributes(destinationName)).HasFlag(FileAttributes.ReadOnly);
		await That(FileSystem).HasFile(backupName).WhoseContent(it => it.IsEquivalentTo(destinationContents));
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
		FileSystem.File.SetAttributes(sourceName, FileAttributes.ReadOnly);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupName);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
			await That(FileSystem).HasFile(sourceName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
			await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(destinationContents));
			await That(FileSystem.File.GetAttributes(destinationName))
				.DoesNotHaveFlag(FileAttributes.ReadOnly);
			await That(FileSystem.File.Exists(backupName)).IsFalse();
		}
		else
		{
			await That(Act).DoesNotThrow();
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
			await That(FileSystem).HasFile(backupName).WhoseContent(it => it.IsEquivalentTo(destinationContents));
		}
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

		FileSystem.File.Replace(sourceName, destinationName, backupName);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
		await That(FileSystem).HasFile(backupName).WhoseContent(it => it.IsEquivalentTo(destinationContents));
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
		var file1 = FileSystem.FileInfo.New(sourceName);
		var file2 = FileSystem.FileInfo.New(destinationName);
		FileSystem.File.Replace(file2.FullName, file1.FullName, null);

		var file3 = FileSystem.FileInfo.New(destinationName);
		FileSystem.File.WriteAllText(destinationName, "def");
		FileSystem.File.Replace(file3.FullName, file1.FullName, null);

		await That(file1).HasContent("def");
	}

	[Test]
	[AutoArguments]
	public async Task Replace_SourceIsDirectoryAndDestinationBelowFile_ShouldThrowCorrectException(
		string sourceName,
		string fileName,
		string destinationName)
	{
		FileSystem.Directory.CreateDirectory(sourceName);
		FileSystem.File.WriteAllText(fileName, "file");
		string destinationPath = FileSystem.Path.Combine(fileName, destinationName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationPath, null);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage("Could not find a part of the path.")
				.Because("on Windows, ReplaceFile fails for the destination before it checks the source");
		}
		else
		{
			await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891)
				.Because("on Unix, .NET rejects a directory as source before it checks the destination");
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_SourceMissingAndDestinationBelowFile_ShouldThrowCorrectException(
		string sourceName,
		string fileName,
		string destinationName)
	{
		FileSystem.File.WriteAllText(fileName, "file");
		string destinationPath = FileSystem.Path.Combine(fileName, destinationName);

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationPath, null);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893).And
				.WithMessage("Could not find a part of the path.")
				.Because("on Windows, ReplaceFile fails for the destination before the missing source");
		}
		else
		{
			await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894).And
				.WithMessage(
					$"Could not find file '{FileSystem.Path.GetFullPath(sourceName)}'.")
				.Because("on Unix, .NET checks the source before the destination");
		}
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

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupName);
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

		void Act()
		{
			using (FileSystemStream _ = FileSystem.File.Open(
				sourceName, FileMode.Open, fileAccess, fileShare))
			{
				FileSystem.File.Replace(sourceName, destinationName, backupName);
			}
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147024864);
			await That(FileSystem).HasFile(sourceName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
			await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(destinationContents));
			await That(FileSystem.File.GetAttributes(destinationName))
				.DoesNotHaveFlag(FileAttributes.ReadOnly);
			await That(FileSystem.File.Exists(backupName)).IsFalse();
		}
		else
		{
			// https://github.com/dotnet/runtime/issues/52700
			await That(Act).DoesNotThrow();
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
			await That(FileSystem).HasFile(backupName).WhoseContent(it => it.IsEquivalentTo(destinationContents));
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

		void Act()
		{
			FileSystem.File.Replace(sourceName, destinationName, backupName);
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

		FileSystem.File.Replace(sourceName, destinationName, null);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
		await That(FileSystem).HasFile(backupName).WhoseContent(it => it.IsEquivalentTo(backupContents));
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

		FileSystem.File.Replace(sourceName, destinationName, null);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WhoseContent(it => it.IsEquivalentTo(sourceContents));
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public async Task Replace_ShouldNeverShowAHalfDoneStateOnUnix(bool withBackup)
	{
		(int destinationMissing, int both, int sourceGoneWithOldDestination, int neither) =
			await ObserveReplaces(withBackup);

		await That(both).IsEqualTo(0)
			.Because("the source never exists next to the replaced destination");
		await That(sourceGoneWithOldDestination).IsEqualTo(0)
			.Because("the source only disappears when it replaces the destination");
		await That(neither).IsEqualTo(0)
			.Because("the source is renamed to the destination in one step");
		if (!Test.RunsOnWindows)
		{
			await That(destinationMissing).IsEqualTo(0)
				.Because("Unix renames the source over the destination in one step");
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_SourceOnOtherVolume_ShouldThrowIOException(
		string sourceName, string destinationName, string backupName)
	{
		string source = FileSystem.Path.Combine(CreateDirectoryOnOtherVolume(), sourceName);
		FileSystem.File.WriteAllText(source, "new");
		FileSystem.File.WriteAllText(destinationName, "old");

		void Act()
		{
			RetryWhileLocked(() => FileSystem.File.Replace(source, destinationName, backupName));
		}

		await That(Act).Throws<IOException>().WithHResult(Test.RunsOnWindows ? -2147023720 : 18);
		await That(FileSystem).HasFile(source).WithContent("new");
		await That(FileSystem).HasFile(destinationName).WithContent("old");
		if (Test.RunsOnWindows)
		{
			await That(FileSystem.File.Exists(backupName)).IsFalse()
				.Because("Windows checks the volumes before it changes anything");
		}
		else
		{
			await That(FileSystem).HasFile(backupName).WithContent("old")
				.Because("Unix creates the backup before the rename fails");
		}
	}

	[Test]
	[AutoArguments]
	public async Task Replace_DestinationOnOtherVolume_ShouldThrowIOException(
		string sourceName, string destinationName)
	{
		string destination = FileSystem.Path.Combine(CreateDirectoryOnOtherVolume(), destinationName);
		FileSystem.File.WriteAllText(sourceName, "new");
		FileSystem.File.WriteAllText(destination, "old");

		void Act()
		{
			RetryWhileLocked(() => FileSystem.File.Replace(sourceName, destination, null));
		}

		await That(Act).Throws<IOException>().WithHResult(Test.RunsOnWindows ? -2147023720 : 18);
		await That(FileSystem).HasFile(sourceName).WithContent("new");
		await That(FileSystem).HasFile(destination).WithContent("old");
	}

	[Test]
	[AutoArguments]
	public async Task Replace_BackupOnOtherVolume_ShouldThrowIOExceptionOnlyOnWindows(
		string sourceName, string destinationName, string backupName)
	{
		string backup = FileSystem.Path.Combine(CreateDirectoryOnOtherVolume(), backupName);
		FileSystem.File.WriteAllText(sourceName, "new");
		FileSystem.File.WriteAllText(destinationName, "old");

		void Act()
		{
			RetryWhileLocked(() => FileSystem.File.Replace(sourceName, destinationName, backup));
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147023721);
			await That(FileSystem).HasFile(sourceName).WithContent("new");
			await That(FileSystem).HasFile(destinationName).WithContent("old");
			await That(FileSystem.File.Exists(backup)).IsFalse();
		}
		else
		{
			await That(Act).DoesNotThrow()
				.Because("Unix copies the destination to the backup, when it cannot link it");
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem).HasFile(destinationName).WithContent("new");
			await That(FileSystem).HasFile(backup).WithContent("old");
		}
	}

	/// <summary>
	///     Replaces fresh files while a concurrent reader counts how often it sees the destination missing, the source
	///     next to the new destination ("both"), the source gone while the destination still has the old content, or
	///     the source gone while the destination is missing ("neither").
	/// </summary>
	private async Task<(int DestinationMissing, int Both, int SourceGoneWithOldDestination, int Neither)>
		ObserveReplaces(bool withBackup)
	{
		const int replaces = 1000;
		const string newContent = "new";
		const string oldContent = "o";
		using CancellationTokenSource stopReader = new();
		using ManualResetEventSlim readerStarted = new();
		CancellationToken stopToken = stopReader.Token;
		int current = -1;
		int checks = 0;
		int destinationMissing = 0;
		int both = 0;
		int sourceGoneWithOldDestination = 0;
		int neither = 0;

		// Every replace uses fresh names: the source only disappears and the destination only changes from the old
		// to the new content. Reading them in this order therefore only counts states that really existed at the
		// second read.
		Task reader = Task.Run(() =>
		{
			readerStarted.Set();
			while (!stopToken.IsCancellationRequested)
			{
				int i = Volatile.Read(ref current);
				if (i < 0)
				{
					continue;
				}

				checks++;
				if (!FileSystem.File.Exists(GetDestinationPath(i)))
				{
					Interlocked.Increment(ref destinationMissing);
				}

				if (HasContent(GetDestinationPath(i), newContent) && FileSystem.File.Exists(GetSourcePath(i)))
				{
					Interlocked.Increment(ref both);
				}

				if (!FileSystem.File.Exists(GetSourcePath(i)) && HasContent(GetDestinationPath(i), oldContent))
				{
					Interlocked.Increment(ref sourceGoneWithOldDestination);
				}

				if (!FileSystem.File.Exists(GetSourcePath(i)) && !FileSystem.File.Exists(GetDestinationPath(i)))
				{
					Interlocked.Increment(ref neither);
				}
			}
		}, CancellationToken);

		try
		{
			// On a busy thread pool the mock can finish all replaces before the reader ran once.
			readerStarted.Wait(CancellationToken);
			for (int i = 0; i < replaces; i++)
			{
				FileSystem.File.WriteAllText(GetSourcePath(i), newContent);
				FileSystem.File.WriteAllText(GetDestinationPath(i), oldContent);
				Volatile.Write(ref current, i);
				int index = i;
				RetryWhileLocked(() => FileSystem.File.Replace(GetSourcePath(index), GetDestinationPath(index),
					withBackup ? $"backup-{index}" : null));
			}
		}
		finally
		{
			stopReader.Cancel();
			await reader;
		}

		await That(checks).IsGreaterThan(0);
		return (destinationMissing, both, sourceGoneWithOldDestination, neither);

		static string GetSourcePath(int i)
		{
			return $"source-{i}";
		}

		static string GetDestinationPath(int i)
		{
			return $"destination-{i}";
		}

		// The destination always exists before and after the replace, so only the length tells the contents apart.
		bool HasContent(string path, string content)
		{
			IFileInfo fileInfo = FileSystem.FileInfo.New(path);
			return fileInfo.Exists && fileInfo.Length == content.Length;
		}
	}
}
