using System.IO;
using Testably.Abstractions.Testing.FileSystem;

namespace Testably.Abstractions.Tests.FileSystem.Directory;

[FileSystemTests]
public class CreateDirectoryTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task CreateDirectory_AlreadyExisting_ShouldDoNothing(string path)
	{
		FileSystem.Directory.CreateDirectory(path);

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		await That(Act).DoesNotThrow();
		await That(FileSystem.Directory.Exists(path)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_ReadOnlyParent_ShouldStillCreateDirectoryUnderWindows(
		string parent,
		string subdirectory)
	{
		string subdirectoryPath = FileSystem.Path.Combine(parent, subdirectory);
		FileSystem.Directory.CreateDirectory(parent);
		FileSystem.DirectoryInfo.New(parent).Attributes = FileAttributes.ReadOnly;

		void Act()
		{
			FileSystem.Directory.CreateDirectory(subdirectoryPath);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).DoesNotThrow();
			await That(FileSystem.Directory.Exists(subdirectoryPath)).IsTrue();
			await That(FileSystem.DirectoryInfo.New(parent).Attributes)
				.HasFlag(FileAttributes.ReadOnly);
		}
		else
		{
			await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
			await That(FileSystem.Directory.Exists(subdirectoryPath)).IsFalse();
		}
	}

	[Test]
	public async Task CreateDirectory_ShouldSupportExtendedLengthPaths()
	{
		Skip.If(!Test.RunsOnWindows);
		Skip.If(Test.IsNetFramework, "Extended-length paths are not supported on .NET Framework.");

		FileSystem.DirectoryInfo.New(@"\\?\c:\bar").Create();

		await That(FileSystem.Directory.Exists(@"\\?\c:\bar")).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_FileWithSameNameAlreadyExists_ShouldThrowIOException(
		string name)
	{
		FileSystem.File.WriteAllText(name, "");

		void Act()
		{
			FileSystem.Directory.CreateDirectory(name);
		}

		await That(Act).Throws<IOException>()
			.WithHResult(Test.RunsOnWindows ? -2147024713 : 17);
		await That(FileSystem.Directory.Exists(name)).IsFalse();
	}

	[Test]
	[AutoArguments("sub")]
	[AutoArguments("sub/deeper")]
	public async Task CreateDirectory_FileInPath_ShouldThrow(string subdirectory, string fileName)
	{
		FileSystem.File.WriteAllText(fileName, "");
		string path = FileSystem.Path.Combine(fileName, subdirectory);

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		if (Test.RunsOnWindows)
		{
			string filePath = FileSystem.Path.GetFullPath(fileName);
			await That(Act).ThrowsExactly<IOException>()
				.WithHResult(-2147024713).And
				.WithMessage(Test.IsNetFramework
					? $"Cannot create \"{filePath}\" because a file or directory with the same name already exists."
					: $"Cannot create '{filePath}' because a file or directory with the same name already exists.")
				.Because(
					"Windows tries to create the path of the file as a directory and reports the file that already exists there, which .NET Framework quotes with double quotes");
		}
		else
		{
			await That(Act).ThrowsExactly<DirectoryNotFoundException>()
				.WithHResult(-2147024893).And
				.WithMessage($"Could not find a part of the path '{FileSystem.Path.GetFullPath(path)}'.")
				.Because("mkdir of the requested path fails with ENOTDIR");
		}

		await That(FileSystem.File.Exists(fileName)).IsTrue();
		await That(FileSystem.Directory.GetFileSystemEntries(".", "*", SearchOption.AllDirectories))
			.HasCount(1).Because("no directory is created below the file");
	}

	[Test]
	public async Task CreateDirectory_Root_ShouldNotThrowException()
	{
		string path = FileTestHelper.RootDrive(Test);
		FileSystem.Directory.CreateDirectory(path);

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		await That(Act).DoesNotThrow();
		await That(FileSystem.Directory.Exists(path)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_ShouldTrimTrailingSpaces_OnWindows(string path)
	{
		string pathWithSpaces = path + "  ";

		IDirectoryInfo result = FileSystem.Directory.CreateDirectory(pathWithSpaces);

		if (Test.RunsOnWindows)
		{
			await That(result.Name).IsEqualTo(path);
		}
		else
		{
			await That(result.Name).IsEqualTo(pathWithSpaces);
		}
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_ShouldAdjustTimes(string path, string subdirectoryName)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		string subdirectoryPath = FileSystem.Path.Combine(path, subdirectoryName);
		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.Directory.CreateDirectory(path);
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);
		DateTime updateTime = TimeSystem.DateTime.UtcNow;

		FileSystem.Directory.CreateDirectory(subdirectoryPath);

		DateTime creationTime = FileSystem.Directory.GetCreationTimeUtc(path);
		DateTime lastAccessTime = FileSystem.Directory.GetLastAccessTimeUtc(path);
		DateTime lastWriteTime = FileSystem.Directory.GetLastWriteTimeUtc(path);

		if (Test.RunsOnWindows)
		{
			await That(creationTime).IsBetween(creationTimeStart).And(creationTimeEnd)
				.Within(TimeComparison.Tolerance);
			await That(lastAccessTime).IsOnOrAfter(updateTime.ApplySystemClockTolerance());
		}
		else
		{
			await That(lastAccessTime).IsBetween(creationTimeStart).And(creationTimeEnd)
				.Within(TimeComparison.Tolerance);
		}

		await That(lastWriteTime).IsOnOrAfter(updateTime.ApplySystemClockTolerance());
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_ShouldAdjustTimesOnlyForDirectParentDirectory(
		string rootPath)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		string subdirectoryLevel1Path =
			FileSystem.Path.Combine(rootPath, "lvl1");
		string subdirectoryLevel2Path =
			FileSystem.Path.Combine(subdirectoryLevel1Path, "lvl2");
		string subdirectoryLevel3Path =
			FileSystem.Path.Combine(subdirectoryLevel2Path, "lvl3");
		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.Directory.CreateDirectory(subdirectoryLevel2Path);
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);

		FileSystem.Directory.CreateDirectory(subdirectoryLevel3Path);

		foreach (string path in new[]
			{
				rootPath, subdirectoryLevel1Path,
			})
		{
			DateTime lastAccessTime =
				FileSystem.Directory.GetLastAccessTimeUtc(path);
			DateTime lastWriteTime =
				FileSystem.Directory.GetLastWriteTimeUtc(path);

			await That(lastAccessTime).IsBetween(creationTimeStart).And(creationTimeEnd)
				.Within(TimeComparison.Tolerance);
			await That(lastWriteTime).IsBetween(creationTimeStart).And(creationTimeEnd)
				.Within(TimeComparison.Tolerance);
		}
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_ShouldSetCreationTime(string path)
	{
		DateTime start = TimeSystem.DateTime.Now;

		FileSystem.Directory.CreateDirectory(path);

		DateTime end = TimeSystem.DateTime.Now;
		DateTime result = FileSystem.Directory.GetCreationTime(path);
		await That(result).IsBetween(start).And(end).Within(TimeComparison.Tolerance);
		await That(result.Kind).IsEqualTo(DateTimeKind.Local);
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_ShouldSetCreationTimeUtc(string path)
	{
		DateTime start = TimeSystem.DateTime.UtcNow;

		FileSystem.Directory.CreateDirectory(path);

		DateTime end = TimeSystem.DateTime.UtcNow;
		DateTime result = FileSystem.Directory.GetCreationTimeUtc(path);
		await That(result).IsBetween(start).And(end).Within(TimeComparison.Tolerance);
		await That(result.Kind).IsEqualTo(DateTimeKind.Utc);
	}

	[Test]
	public async Task CreateDirectory_NullCharacter_ShouldThrowArgumentException()
	{
		string path = "foo\0bar";

		void Act() => FileSystem.Directory.CreateDirectory(path);

		await That(Act).Throws<ArgumentException>().WithHResult(-2147024809);
	}

	[Test]
	public async Task CreateDirectory_ShouldCreateDirectoryInBasePath()
	{
		IDirectoryInfo result = FileSystem.Directory.CreateDirectory("foo");

		await That(FileSystem.Directory.Exists("foo")).IsTrue();
		await That(result.FullName).StartsWith(BasePath);
	}

	[Test]
	public async Task CreateDirectory_ShouldCreateParentDirectories()
	{
		string directoryLevel1 = "lvl1";
		string directoryLevel2 = "lvl2";
		string directoryLevel3 = "lvl3";
		string path =
			FileSystem.Path.Combine(directoryLevel1, directoryLevel2, directoryLevel3);

		IDirectoryInfo result = FileSystem.Directory.CreateDirectory(path);

		await That(result.Name).IsEqualTo(directoryLevel3);
		await That(result.Parent!.Name).IsEqualTo(directoryLevel2);
		await That(result.Parent.Parent!.Name).IsEqualTo(directoryLevel1);
		await That(result.Exists).IsTrue();
		await That(result.Parent.Exists).IsTrue();
		await That(result.Parent.Parent.Exists).IsTrue();
	}

#if NETFRAMEWORK
	[Test]
	[Arguments("/")]
	[Arguments("\\")]
	public async Task CreateDirectory_TrailingDirectorySeparator_ShouldNotBeTrimmed(
		string suffix)
	{
		string nameWithSuffix = "foobar" + suffix;
		string expectedName = nameWithSuffix;
		expectedName = expectedName.TrimEnd(' ');

		IDirectoryInfo result =
			FileSystem.Directory.CreateDirectory(nameWithSuffix);

		await That(result.Name).IsEqualTo(expectedName.TrimEnd(
			FileSystem.Path.DirectorySeparatorChar,
			FileSystem.Path.AltDirectorySeparatorChar));
		await That(result.FullName).IsEqualTo(System.IO.Path.Combine(BasePath, expectedName
			.Replace(FileSystem.Path.AltDirectorySeparatorChar,
				FileSystem.Path.DirectorySeparatorChar)));
		await That(FileSystem.Directory.Exists(nameWithSuffix)).IsTrue();
	}
#endif

	[Test]
	public async Task
		CreateDirectory_WithoutAccessRightsToParent_ShouldThrowUnauthorizedAccessException()
	{
		Skip.IfNot(Test.RunsOnWindows);

		string restrictedDirectory = @"C:\Windows\WaaS";
		if (FileSystem is MockFileSystem mockFileSystem)
		{
			restrictedDirectory = @"C:\Restricted directory";
			mockFileSystem.Directory.CreateDirectory(restrictedDirectory);
			mockFileSystem.WithAccessControlStrategy(
				new DefaultAccessControlStrategy((p, _, _)
					=> !restrictedDirectory.Equals(p, StringComparison.Ordinal)));
		}

		string path = FileSystem.Path.Combine(restrictedDirectory, "my-subdirectory");

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		await That(Act).Throws<UnauthorizedAccessException>()
			.WithHResult(-2147024891).And
			.WithMessage($"Access to the path '{path}' is denied.");
	}

#if NETFRAMEWORK
	[Test]
	[Arguments("")]
	[Arguments(" ")]
	public async Task CreateDirectory_EmptyOrWhitespace_ShouldReturnEmptyString(
		string suffix)
	{
		string nameWithSuffix = "foobar" + suffix;
		string expectedName = nameWithSuffix;
		expectedName = expectedName.TrimEnd(' ');

		IDirectoryInfo result =
			FileSystem.Directory.CreateDirectory(nameWithSuffix);

		await That(result.Name).IsEqualTo(expectedName.TrimEnd(
			FileSystem.Path.DirectorySeparatorChar,
			FileSystem.Path.AltDirectorySeparatorChar));
		await That(result.FullName).IsEqualTo(System.IO.Path.Combine(BasePath, expectedName
			.Replace(FileSystem.Path.AltDirectorySeparatorChar,
				FileSystem.Path.DirectorySeparatorChar)));
		await That(FileSystem.Directory.Exists(nameWithSuffix)).IsTrue();
	}
#else
	[Test]
	[Arguments("")]
	[Arguments(" ")]
	[Arguments("/")]
	[Arguments("\\")]
	public async Task CreateDirectory_TrailingDirectorySeparator_ShouldNotBeTrimmed(
		string suffix)
	{
		string nameWithSuffix = "foobar" + suffix;
		string expectedName = nameWithSuffix;
		if (Test.RunsOnWindows)
		{
			expectedName = expectedName.TrimEnd(' ');
		}
		else if (string.Equals(suffix, "\\", StringComparison.Ordinal))
		{
			//This case is only supported on Windows
			return;
		}

		IDirectoryInfo result =
			FileSystem.Directory.CreateDirectory(nameWithSuffix);

		await That(result.Name).IsEqualTo(expectedName.TrimEnd(
			FileSystem.Path.DirectorySeparatorChar,
			FileSystem.Path.AltDirectorySeparatorChar));
		await That(result.FullName).IsEqualTo(
			$"{BasePath}{FileSystem.Path.DirectorySeparatorChar}{expectedName}"
				.Replace(FileSystem.Path.AltDirectorySeparatorChar,
					FileSystem.Path.DirectorySeparatorChar));
		await That(FileSystem.Directory.Exists(nameWithSuffix)).IsTrue();
	}
#endif

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task CreateDirectory_BelowDirectorySymbolicLink_ShouldCreateDirectoryInTarget(
		string link, string targetDirectory, string subdirectory)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);
		string path = FileSystem.Path.Combine(link, subdirectory, "nested");

		IDirectoryInfo result = FileSystem.Directory.CreateDirectory(path);

		await That(result.FullName).IsEqualTo(FileSystem.Path.GetFullPath(path));
		await That(FileSystem.Directory.Exists(
			FileSystem.Path.Combine(targetDirectory, subdirectory, "nested"))).IsTrue();
		await That(FileSystem.Directory.GetDirectories(link))
			.IsEqualTo([FileSystem.Path.Combine(link, subdirectory)]);
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_BelowDirectorySymbolicLinkToMissingTarget_ShouldThrowAndNotCreateTarget(
		string link, string missingDirectory, string subdirectory)
	{
		FileSystem.Directory.CreateSymbolicLink(link, missingDirectory);
		string path = FileSystem.Path.Combine(link, subdirectory);

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(-2147024893);
		await That(FileSystem.Directory.Exists(missingDirectory)).IsFalse()
			.Because("the missing target of a link is never created through the link");
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_NestedBelowDirectorySymbolicLinkToMissingTarget_ShouldThrowDirectoryNotFoundException(
		string link, string missingDirectory, string subdirectory)
	{
		FileSystem.Directory.CreateSymbolicLink(link, missingDirectory);
		string firstMissingDirectory = FileSystem.Path.Combine(link, subdirectory);
		string path = FileSystem.Path.Combine(firstMissingDirectory, "nested");

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>()
				.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
				.WithHResult(-2147024893)
				.Because("Windows names the requested path");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>()
				.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(firstMissingDirectory)}'").And
				.WithHResult(-2147024893)
				.Because("Unix creates the missing directories top-down and names the first one that fails");
		}

		await That(FileSystem.Directory.Exists(missingDirectory)).IsFalse()
			.Because("the missing target of a link is never created through the link");
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_NestedBelowDirectorySymbolicLinkToMissingTargetBelowFile_ShouldThrowForFullPath(
		string link, string targetFile, string subdirectory)
	{
		FileSystem.File.WriteAllText(targetFile, "foo");
		FileSystem.Directory.CreateSymbolicLink(link, FileSystem.Path.Combine(targetFile, "missing"));
		string path = FileSystem.Path.Combine(link, subdirectory, "nested");

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(-2147024893)
			.Because("the path through the link is below a file, so it fails for the requested path before any directory is created");
		await That(FileSystem.File.Exists(targetFile)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_NestedBelowDirectorySymbolicLinkToMissingTarget_ShouldThrowForFullPath(
		string link, string missingDirectory, string subdirectory, string fileName)
	{
		FileSystem.Directory.CreateSymbolicLink(link, missingDirectory);
		string path = FileSystem.Path.Combine(link, subdirectory, fileName);

		void Act()
		{
			FileSystem.File.WriteAllText(path, "foo");
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(-2147024893)
			.Because("creating a file does not create missing directories, so the requested path is named");
		await That(FileSystem.Directory.Exists(missingDirectory)).IsFalse()
			.Because("the missing target of a link is never created through the link");
	}

	[Test]
	[AutoArguments]
	public async Task CreateDirectory_BelowDirectorySymbolicLinkToFile_ShouldThrowAndNotCreateDirectory(
		string link, string targetFile, string subdirectory)
	{
		FileSystem.File.WriteAllText(targetFile, "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetFile);
		string path = FileSystem.Path.Combine(link, subdirectory);

		void Act()
		{
			FileSystem.Directory.CreateDirectory(path);
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(-2147024893)
			.Because("Unix maps ENOTDIR to a DirectoryNotFoundException as Windows does with ERROR_PATH_NOT_FOUND");
		await That(FileSystem.File.Exists(targetFile)).IsTrue();
		await That(FileSystem.Directory.Exists(FileSystem.Path.Combine(targetFile, subdirectory))).IsFalse();
	}
#endif
}
