using System.IO;
using System.Text;
using Testably.Abstractions.Testing.FileSystem;

namespace Testably.Abstractions.Tests.FileSystem.File;

[FileSystemTests]
public class WriteAllTextTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task WriteAllText_MissingDirectory_ShouldThrowDirectoryNotFoundException(
		string directory, string path)
	{
		string fullPath = FileSystem.Path.Combine(directory, path);

		void Act()
		{
			FileSystem.File.WriteAllText(fullPath, "foo");
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithHResult(-2147024893).And
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(fullPath)}'");
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_ParentIsFile_ShouldThrowDirectoryNotFoundException(
		string fileName, string path)
	{
		FileSystem.File.WriteAllText(fileName, "");
		string fullPath = FileSystem.Path.Combine(fileName, path);

		void Act()
		{
			FileSystem.File.WriteAllText(fullPath, "foo");
		}

		await That(Act).ThrowsExactly<DirectoryNotFoundException>()
			.WithHResult(-2147024893).And
			.WithMessage($"Could not find a part of the path '{FileSystem.Path.GetFullPath(fullPath)}'.")
			.Because("Windows fails with ERROR_PATH_NOT_FOUND and Unix with ENOTDIR for the path to create");
		await That(FileSystem.File.ReadAllText(fileName)).IsEmpty();
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_PreviousFile_ShouldOverwriteFileWithText(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, "foo");

		FileSystem.File.WriteAllText(path, contents);

		string result = FileSystem.File.ReadAllText(path);
		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_PreviousFile_WhenEncodingFails_ShouldClearFile(string path)
	{
		FileSystem.File.WriteAllText(path, "foo");

		void Act()
		{
			FileSystem.File.WriteAllText(path, "\uD800", new UTF8Encoding(false, true));
		}

		await That(Act).Throws<EncoderFallbackException>();
		await That(FileSystem.File.ReadAllBytes(path)).IsEmpty();
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_ShouldAdjustTimes(string path, string contents)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.File.WriteAllText(path, "foo");
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);
		DateTime updateTime = TimeSystem.DateTime.UtcNow;

		FileSystem.File.WriteAllText(path, contents);

		DateTime creationTime = FileSystem.File.GetCreationTimeUtc(path);
		DateTime lastAccessTime = FileSystem.File.GetLastAccessTimeUtc(path);
		DateTime lastWriteTime = FileSystem.File.GetLastWriteTimeUtc(path);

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
	public async Task WriteAllText_ShouldCreateFileWithByteOrderMark(
		string path)
	{
		byte[] expectedBytes = [255, 254, 0, 0, 65, 0, 0, 0, 65, 0, 0, 0];

		FileSystem.File.WriteAllText(path, "AA", Encoding.UTF32);

		await That(FileSystem).HasFile(path).WithContent(expectedBytes);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_ShouldCreateFileWithText(string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		string result = FileSystem.File.ReadAllText(path);
		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_SpecialCharacters_ShouldReturnSameText(string path)
	{
		char[] specialCharacters =
		[
			'Ä',
			'Ö',
			'Ü',
			'ä',
			'ö',
			'ü',
			'ß',
		];
		foreach (char specialCharacter in specialCharacters)
		{
			string contents = "_" + specialCharacter;
			FileSystem.File.WriteAllText(path, contents);

			string result = FileSystem.File.ReadAllText(path);

			await That(result).IsEqualTo(contents)
				.Because($"{contents} should be encoded and decoded identical.");
		}
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_WhenContentIsNull_ShouldNotThrowException(string path)
	{
		void Act()
		{
			FileSystem.File.WriteAllText(path, null);
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments]
	public async Task
		WriteAllText_WhenDirectoryWithSameNameExists_ShouldThrowUnauthorizedAccessException(
			string path)
	{
		FileSystem.Directory.CreateDirectory(path);

		void Act()
		{
			FileSystem.File.WriteAllText(path, null);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
		await That(FileSystem.Directory.Exists(path)).IsTrue();
		await That(FileSystem.File.Exists(path)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task
		WriteAllText_WhenFileIsHidden_ShouldThrowUnauthorizedAccessException_OnWindows(
			string path, string contents)
	{
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.File.WriteAllText(path, null);
		FileSystem.File.SetAttributes(path, FileAttributes.Hidden);

		void Act()
		{
			FileSystem.File.WriteAllText(path, contents);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_WhenFileIsReadOnlyAndContentIsNull_ShouldThrowUnauthorizedAccessException(
		string path)
	{
		FileSystem.File.WriteAllText(path, "foo");
		FileSystem.File.SetAttributes(path, FileAttributes.ReadOnly);

		void Act()
		{
			FileSystem.File.WriteAllText(path, null);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
		await That(FileSystem.File.ReadAllText(path)).IsEqualTo("foo");
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_WhenFileIsReadOnly_ShouldThrowUnauthorizedAccessException(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, "foo");
		FileSystem.File.SetAttributes(path, FileAttributes.ReadOnly);

		void Act()
		{
			FileSystem.File.WriteAllText(path, contents);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
		await That(FileSystem.File.ReadAllText(path)).IsEqualTo("foo");
	}

	[Test]
	public async Task
		WriteAllText_WithoutAccessRightsToParentDirectory_ShouldThrowUnauthorizedAccessException()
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

		string path = FileSystem.Path.Combine(restrictedDirectory, "my-file.txt");

		void Act()
		{
			FileSystem.File.WriteAllText(path, "some-content");
		}

		await That(Act).Throws<UnauthorizedAccessException>()
			.WithHResult(-2147024891).And
			.WithMessage($"Access to the path '{path}' is denied.");
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_WithoutEncoding_ShouldUseUtf8(
		string path)
	{
		string contents = "breuß";

		FileSystem.File.WriteAllText(path, contents);

		byte[] bytes = FileSystem.File.ReadAllBytes(path);
		await That(bytes.Length).IsEqualTo(6);
	}

#if FEATURE_FILE_SPAN
	[Test]
	[AutoArguments]
	public async Task WriteAllText_Span_MissingDirectory_ShouldThrowDirectoryNotFoundException(
		string directory, string path)
	{
		string fullPath = FileSystem.Path.Combine(directory, path);

		void Act()
		{
			FileSystem.File.WriteAllText(fullPath, "foo".AsSpan());
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithHResult(-2147024893).And
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(fullPath)}'");
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_Span_PreviousFile_ShouldOverwriteFileWithText(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, "foo");

		FileSystem.File.WriteAllText(path, contents.AsSpan());

		string result = FileSystem.File.ReadAllText(path);
		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_Span_ShouldAdjustTimes(string path, string contents)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.File.WriteAllText(path, "foo");
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);
		DateTime updateTime = TimeSystem.DateTime.UtcNow;

		FileSystem.File.WriteAllText(path, contents.AsSpan());

		DateTime creationTime = FileSystem.File.GetCreationTimeUtc(path);
		DateTime lastAccessTime = FileSystem.File.GetLastAccessTimeUtc(path);
		DateTime lastWriteTime = FileSystem.File.GetLastWriteTimeUtc(path);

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
	public async Task WriteAllText_Span_ShouldCreateFileWithByteOrderMark(
		string path)
	{
		byte[] expectedBytes = [255, 254, 0, 0, 65, 0, 0, 0, 65, 0, 0, 0];

		FileSystem.File.WriteAllText(path, "AA".AsSpan(), Encoding.UTF32);

		await That(FileSystem).HasFile(path).WithContent(expectedBytes);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_Span_ShouldCreateFileWithText(string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents.AsSpan());

		string result = FileSystem.File.ReadAllText(path);
		await That(result).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_Span_SpecialCharacters_ShouldReturnSameText(string path)
	{
		char[] specialCharacters =
		[
			'Ä',
			'Ö',
			'Ü',
			'ä',
			'ö',
			'ü',
			'ß',
		];
		foreach (char specialCharacter in specialCharacters)
		{
			string contents = "_" + specialCharacter;
			FileSystem.File.WriteAllText(path, contents.AsSpan());

			string result = FileSystem.File.ReadAllText(path);

			await That(result).IsEqualTo(contents)
				.Because($"{contents} should be encoded and decoded identical.");
		}
	}

	[Test]
	[AutoArguments]
	public async Task
		WriteAllText_Span_WhenDirectoryWithSameNameExists_ShouldThrowUnauthorizedAccessException(
			string path)
	{
		FileSystem.Directory.CreateDirectory(path);

		void Act()
		{
			FileSystem.File.WriteAllText(path, "".AsSpan());
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
		await That(FileSystem.Directory.Exists(path)).IsTrue();
		await That(FileSystem.File.Exists(path)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task
		WriteAllText_Span_WhenFileIsHidden_ShouldThrowUnauthorizedAccessException_OnWindows(
			string path, string contents)
	{
		Skip.IfNot(Test.RunsOnWindows);

		FileSystem.File.WriteAllText(path, null);
		FileSystem.File.SetAttributes(path, FileAttributes.Hidden);

		void Act()
		{
			FileSystem.File.WriteAllText(path, contents.AsSpan());
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_Span_WithoutEncoding_ShouldUseUtf8(
		string path)
	{
		string contents = "breuß";

		FileSystem.File.WriteAllText(path, contents.AsSpan());

		byte[] bytes = FileSystem.File.ReadAllBytes(path);
		await That(bytes.Length).IsEqualTo(6);
	}
#endif

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task WriteAllText_SymbolicLink_ShouldWriteToTargetAndKeepLink(
		string path, string pathToTarget, string contents)
	{
		FileSystem.File.WriteAllText(pathToTarget, "foo");
		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		FileSystem.File.WriteAllText(path, contents);

		await That(FileSystem.File.ReadAllText(pathToTarget)).IsEqualTo(contents);
		await That(FileSystem.File.GetAttributes(path)).HasFlag(FileAttributes.ReparsePoint)
			.Because("writing through a link does not replace the link with a regular file");
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_SymbolicLinkToMissingTarget_ShouldCreateTarget(
		string path, string pathToTarget, string contents)
	{
		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		FileSystem.File.WriteAllText(path, contents);

		await That(FileSystem.File.ReadAllText(pathToTarget)).IsEqualTo(contents);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_SymbolicLinkToTargetInMissingDirectory_ShouldThrowNotFoundException(
		string path, string missingDirectory, string fileName)
	{
		FileSystem.File.CreateSymbolicLink(path, FileSystem.Path.Combine(missingDirectory, fileName));
		string expectedPath = FileSystem.Path.GetFullPath(path);

		void Act()
		{
			FileSystem.File.WriteAllText(path, "foo");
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
	public async Task WriteAllText_SymbolicLinkToTargetBelowFile_ShouldThrowDirectoryNotFoundException(
		string path, string existingFile, string fileName)
	{
		FileSystem.File.WriteAllText(existingFile, "foo");
		FileSystem.File.CreateSymbolicLink(path, FileSystem.Path.Combine(existingFile, fileName));

		void Act()
		{
			FileSystem.File.WriteAllText(path, "bar");
		}

		await That(Act).Throws<DirectoryNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
			.WithHResult(-2147024893);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_BelowDirectorySymbolicLink_ShouldCreateFileInTarget(
		string link, string targetDirectory, string fileName, string contents)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);

		FileSystem.File.WriteAllText(FileSystem.Path.Combine(link, fileName), contents);

		await That(FileSystem.File.ReadAllText(FileSystem.Path.Combine(targetDirectory, fileName)))
			.IsEqualTo(contents);
		await That(FileSystem.Directory.GetFiles(targetDirectory))
			.IsEqualTo([FileSystem.Path.Combine(targetDirectory, fileName)]);
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_BelowDirectorySymbolicLinkToFile_ShouldThrowAndNotCreateFile(
		string link, string targetFile, string fileName)
	{
		FileSystem.File.WriteAllText(targetFile, "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetFile);
		string path = FileSystem.Path.Combine(link, fileName);

		void Act()
		{
			FileSystem.File.WriteAllText(path, "bar");
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<DirectoryNotFoundException>()
				.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(path)}'").And
				.WithHResult(-2147024893);
		}
		else
		{
			await That(Act).Throws<IOException>().WithHResult(20);
		}

		await That(FileSystem.File.ReadAllText(targetFile)).IsEqualTo("foo");
	}

	[Test]
	[AutoArguments]
	public async Task WriteAllText_BelowDirectorySymbolicLinkCycle_ShouldThrowIOException(
		string link1, string link2, string fileName)
	{
		FileSystem.Directory.CreateSymbolicLink(link1, link2);
		FileSystem.Directory.CreateSymbolicLink(link2, link1);
		int eloop = Test.RunsOnMac ? 62 : 40;

		void Act()
		{
			FileSystem.File.WriteAllText(FileSystem.Path.Combine(link1, fileName), "foo");
		}

		await That(Act).Throws<IOException>()
			.WithHResult(Test.RunsOnWindows ? -2147022975 : eloop);
	}
#endif
}
