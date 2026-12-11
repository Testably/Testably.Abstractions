using AutoFixture;
using System.IO;
using System.Text;

namespace Testably.Abstractions.Tests.FileSystem.File;

[FileSystemTests]
public class ReadAllTextTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task ReadAllText_FilenameNotOnWindows_ShouldBeCaseSensitive(
		string path, string contents1, string contents2)
	{
		Skip.If(Test.RunsOnWindows,
			"File names are case-insensitive only on Windows.");

		FileSystem.File.WriteAllText(path.ToUpperInvariant(), contents1);
		FileSystem.File.WriteAllText(path.ToLowerInvariant(), contents2);

		string result = FileSystem.File.ReadAllText(path.ToLowerInvariant());

		await That(result).IsEqualTo(contents2);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_FilenameOnWindows_ShouldBeCaseInsensitive(
		string path, string contents)
	{
		Skip.IfNot(Test.RunsOnWindows,
			"File names are case-insensitive only on Windows.");

		FileSystem.File.WriteAllText(path.ToUpperInvariant(), contents);

		string result = FileSystem.File.ReadAllText(path.ToLowerInvariant());

		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_MissingFile_ShouldThrowFileNotFoundException(string path)
	{
		void Act()
		{
			FileSystem.File.ReadAllText(path);
		}

		await That(Act).ThrowsExactly<FileNotFoundException>()
			.WithHResult(-2147024894).And
			.WithMessage($"*'{FileSystem.Path.GetFullPath(path)}'*").AsWildcard();
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_NullEncoding_ShouldThrowArgumentNullException(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		void Act()
		{
			FileSystem.File.ReadAllText(path, null!);
		}

		await That(Act).Throws<ArgumentNullException>()
			.WithHResult(-2147467261).And
			.WithParamName("encoding");
	}

	[Test]
	[Arguments("41C3")]
	[Arguments("41E282")]
	[Arguments("41FF42")]
	[Arguments("8041")]
	[Arguments("41C3A9")]
	public async Task ReadAllText_WithInvalidOrIncompleteUtf8_ShouldDecodeLikeStreamReader(
		string hexBytes)
	{
		byte[] bytes = new byte[hexBytes.Length / 2];
		for (int i = 0; i < bytes.Length; i++)
		{
			bytes[i] = Convert.ToByte(hexBytes.Substring(2 * i, 2), 16);
		}

		string expected;
		using (StreamReader reader = new(new MemoryStream(bytes), Encoding.UTF8))
		{
			expected = reader.ReadToEnd();
		}

		FileSystem.File.WriteAllBytes("foo.txt", bytes);

		string result = FileSystem.File.ReadAllText("foo.txt");

		await That(result).IsEqualTo(expected);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_ShouldAdjustTimes(string path, string contents)
	{
		Skip.If(Test.IsNetFramework && FileSystem is RealFileSystem,
			"Works unreliable on .NET Framework");
		SkipIfLongRunningTestsShouldBeSkipped();

		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.File.WriteAllText(path, contents);
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);
		DateTime updateTime = TimeSystem.DateTime.UtcNow;

		_ = FileSystem.File.ReadAllText(path);

		DateTime creationTime = FileSystem.File.GetCreationTimeUtc(path);
		DateTime lastAccessTime = FileSystem.File.GetLastAccessTimeUtc(path);
		DateTime lastWriteTime = FileSystem.File.GetLastWriteTimeUtc(path);

		if (Test.RunsOnWindows)
		{
			await That(creationTime).IsBetween(creationTimeStart).And(creationTimeEnd)
				.Within(TimeComparison.Tolerance);
			await That(lastAccessTime).IsBetween(creationTimeStart).And(creationTimeEnd)
				.Within(TimeComparison.Tolerance);
		}
		else
		{
			await That(lastAccessTime).IsOnOrAfter(updateTime.ApplySystemClockTolerance());
		}

		await That(lastWriteTime).IsBetween(creationTimeStart).And(creationTimeEnd)
			.Within(TimeComparison.Tolerance);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_ShouldTolerateAltDirectorySeparatorChar(
		string contents, string directory, string fileName)
	{
		FileSystem.Directory.CreateDirectory(directory);
		string filePath = $"{directory}{FileSystem.Path.DirectorySeparatorChar}{fileName}";
		string altFilePath = $"{directory}{FileSystem.Path.AltDirectorySeparatorChar}{fileName}";
		FileSystem.File.WriteAllText(filePath, contents);

		string result = FileSystem.File.ReadAllText(altFilePath);

		await That(result).IsEqualTo(contents);
	}

	[Test]
	[MethodDataSource(typeof(TestData), nameof(TestData.GetEncodingDifference))]
	public async Task ReadAllText_WithDifferentEncoding_ShouldNotReturnWrittenText(
		string contents, Encoding writeEncoding, Encoding readEncoding)
	{
		string path = new Fixture().Create<string>();
		FileSystem.File.WriteAllText(path, contents, writeEncoding);

		string result = FileSystem.File.ReadAllText(path, readEncoding);

		await That(result).IsNotEqualTo(contents).Because(
			$"{contents} should be different when encoding from {writeEncoding} to {readEncoding}.");
	}

	[Test]
	[MethodDataSource(typeof(TestData), nameof(TestData.GetEncodingsForReadAllText))]
	public async Task ReadAllText_WithoutReadEncoding_ShouldReturnWrittenText(
		Encoding writeEncoding)
	{
		string contents = Guid.NewGuid().ToString();
		string path = new Fixture().Create<string>();
		FileSystem.File.WriteAllText(path, contents, writeEncoding);

		string result = FileSystem.File.ReadAllText(path);

		await That(result).IsEqualTo(contents)
			.Because(
				$"{contents} should not be different when no read encoding is used for write encoding: {writeEncoding}.");
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_WithStarCharacter_ShouldThrowException(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		void Act()
		{
			FileSystem.File.ReadAllText(path.Substring(0, 3) + "*" + path.Substring(8));
		}

		await That(Act).Throws();
	}

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLink_ShouldReadTarget(
		string path, string pathToTarget, string contents)
	{
		FileSystem.File.WriteAllText(pathToTarget, contents);
		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		string result = FileSystem.File.ReadAllText(path);

		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLinkChain_ShouldReadFinalTarget(
		string path, string pathToIntermediateLink, string pathToTarget, string contents)
	{
		FileSystem.File.WriteAllText(pathToTarget, contents);
		FileSystem.File.CreateSymbolicLink(pathToIntermediateLink, pathToTarget);
		FileSystem.File.CreateSymbolicLink(path, pathToIntermediateLink);

		string result = FileSystem.File.ReadAllText(path);

		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLinkCycle_ShouldThrowIOException(
		string path1, string path2)
	{
		FileSystem.File.CreateSymbolicLink(path1, path2);
		FileSystem.File.CreateSymbolicLink(path2, path1);
		int eloop = Test.RunsOnMac ? 62 : 40;

		void Act()
		{
			FileSystem.File.ReadAllText(path1);
		}

		await That(Act).Throws<IOException>()
			.WithHResult(Test.RunsOnWindows ? -2147022975 : eloop);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLinkToMissingTarget_ShouldThrowFileNotFoundException(
		string path, string pathToTarget)
	{
		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		void Act()
		{
			FileSystem.File.ReadAllText(path);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(-2147024894);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLinkToTargetInMissingDirectory_ShouldThrowNotFoundException(
		string path, string missingDirectory, string fileName)
	{
		FileSystem.File.CreateSymbolicLink(path, FileSystem.Path.Combine(missingDirectory, fileName));
		string expectedPath = FileSystem.Path.GetFullPath(path);

		void Act()
		{
			FileSystem.File.ReadAllText(path);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>()
				.WithMessage().Containing($"'{expectedPath}'").And
				.WithHResult(-2147024893);
		}
		else
		{
			await That(Act).Throws<FileNotFoundException>()
				.WithMessage().Containing($"'{expectedPath}'").And
				.WithHResult(-2147024894)
				.Because("Unix only blames the directory of the opened path, which is the directory of the link");
		}
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLinkWithRelativeTarget_ShouldResolveTargetFromLinkDirectory(
		string directory, string path, string pathToTarget, string contents)
	{
		FileSystem.Directory.CreateDirectory(directory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(directory, pathToTarget), contents);
		FileSystem.File.CreateSymbolicLink(FileSystem.Path.Combine(directory, path), pathToTarget);

		string result = FileSystem.File.ReadAllText(FileSystem.Path.Combine(directory, path));

		await That(result).IsEqualTo(contents)
			.Because("a relative link target is resolved from the directory of the link");
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_DirectorySymbolicLinkChainInPath_ShouldReadFileInFinalTarget(
		string link, string intermediateLink, string targetDirectory, string fileName,
		string contents)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, fileName), contents);
		FileSystem.Directory.CreateSymbolicLink(intermediateLink, targetDirectory);
		FileSystem.Directory.CreateSymbolicLink(link, intermediateLink);

		string result = FileSystem.File.ReadAllText(FileSystem.Path.Combine(link, fileName));

		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_DirectorySymbolicLinkCycleInPath_ShouldThrowIOException(
		string link1, string link2, string fileName)
	{
		FileSystem.Directory.CreateSymbolicLink(link1, link2);
		FileSystem.Directory.CreateSymbolicLink(link2, link1);
		int eloop = Test.RunsOnMac ? 62 : 40;

		void Act()
		{
			FileSystem.File.ReadAllText(FileSystem.Path.Combine(link1, fileName));
		}

		await That(Act).Throws<IOException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(FileSystem.Path.Combine(link1, fileName))}'")
			.And
			.WithHResult(Test.RunsOnWindows ? -2147022975 : eloop);
		await That(FileSystem.File.Exists(FileSystem.Path.Combine(link1, fileName))).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_DirectorySymbolicLinkCycleDeeperInPath_ShouldThrowIOException(
		string link1, string link2, string subdirectory, string fileName)
	{
		FileSystem.Directory.CreateSymbolicLink(link1, link2);
		FileSystem.Directory.CreateSymbolicLink(link2, link1);
		string path = FileSystem.Path.Combine(link1, subdirectory, fileName);
		int eloop = Test.RunsOnMac ? 62 : 40;

		void Act()
		{
			FileSystem.File.ReadAllText(path);
		}

		await That(Act).Throws<IOException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(Test.RunsOnWindows ? -2147022975 : eloop);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_DirectorySymbolicLinkInPath_ShouldReadFileInTarget(
		string link, string targetDirectory, string fileName, string contents)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, fileName), contents);
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);

		string result = FileSystem.File.ReadAllText(FileSystem.Path.Combine(link, fileName));

		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_DirectorySymbolicLinkInPathWithDifferentCase_ShouldDependOnCaseSensitivity(
		string link, string targetDirectory, string fileName, string contents)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, fileName), contents);
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);
		string path = FileSystem.Path.Combine(link.ToUpperInvariant(), fileName);

		Exception? exception = Record.Exception(() => FileSystem.File.ReadAllText(path));

		if (Test.RunsOnLinux)
		{
			await That(exception).IsExactly<DirectoryNotFoundException>()
				.Because("Linux file names are case-sensitive");
		}
		else
		{
			await That(exception).IsNull();
		}
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_DirectorySymbolicLinkToMissingTargetInPath_ShouldThrowDirectoryNotFoundException(
		string link, string missingDirectory, string fileName)
	{
		FileSystem.Directory.CreateSymbolicLink(link, missingDirectory);
		string path = FileSystem.Path.Combine(link, fileName);

		void Act()
		{
			FileSystem.File.ReadAllText(path);
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(-2147024893);
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_DirectorySymbolicLinkWithRelativeTargetInPath_ShouldResolveTargetFromLinkDirectory(
		string directory, string link, string targetDirectory, string fileName, string contents)
	{
		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(directory, targetDirectory));
		FileSystem.File.WriteAllText(
			FileSystem.Path.Combine(directory, targetDirectory, fileName), contents);
		FileSystem.Directory.CreateSymbolicLink(FileSystem.Path.Combine(directory, link), targetDirectory);

		string result = FileSystem.File.ReadAllText(FileSystem.Path.Combine(directory, link, fileName));

		await That(result).IsEqualTo(contents)
			.Because("a relative link target is resolved from the directory of the link");
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_ParentOfDirectorySymbolicLinkInPath_ShouldResolveLexically(
		string link, string directory, string targetDirectory, string fileName)
	{
		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(directory, targetDirectory));
		FileSystem.File.WriteAllText(fileName, "next to the link");
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(directory, fileName), "next to the target");
		FileSystem.Directory.CreateSymbolicLink(link,
			FileSystem.Path.Combine(directory, targetDirectory));

		string result = FileSystem.File.ReadAllText(FileSystem.Path.Combine(link, "..", fileName));

		await That(result).IsEqualTo("next to the link")
			.Because(".NET removes `..` from the full path before the operating system resolves the link");
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLinkWithRelativeTargetBelowDirectorySymbolicLink_ShouldResolveTargetFromTargetDirectory(
		string link, string parent, string targetDirectory, string fileLink, string fileName,
		string contents)
	{
		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(parent, targetDirectory));
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(parent, fileName), contents);
		FileSystem.File.CreateSymbolicLink(FileSystem.Path.Combine(parent, targetDirectory, fileLink),
			FileSystem.Path.Combine("..", fileName));
		FileSystem.Directory.CreateSymbolicLink(link, FileSystem.Path.Combine(parent, targetDirectory));

		string result = FileSystem.File.ReadAllText(FileSystem.Path.Combine(link, fileLink));

		await That(result).IsEqualTo(contents)
			.Because("the relative target is resolved from the directory the file link is in, not from the given path");
	}

	[Test]
	[AutoArguments]
	public async Task ReadAllText_SymbolicLinkToFileBelowDirectorySymbolicLink_ShouldReadTarget(
		string path, string link, string targetDirectory, string fileName, string contents)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, fileName), contents);
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);
		FileSystem.File.CreateSymbolicLink(path, FileSystem.Path.Combine(link, fileName));

		string result = FileSystem.File.ReadAllText(path);

		await That(result).IsEqualTo(contents);
	}
#endif
}
