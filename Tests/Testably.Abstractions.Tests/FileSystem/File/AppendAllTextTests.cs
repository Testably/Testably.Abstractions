using AutoFixture;
using System.IO;
using System.Text;

namespace Testably.Abstractions.Tests.FileSystem.File;

[FileSystemTests]
public class AppendAllTextTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task AppendAllText_ExistingFile_ShouldAppendLinesToFile(
		string path, string previousContents, string contents)
	{
		FileSystem.File.AppendAllText(path, previousContents);

		FileSystem.File.AppendAllText(path, contents);

		await That(FileSystem).HasFile(path).WithContent(previousContents + contents);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_MissingDirectory_ShouldThrowDirectoryNotFoundException(
		string missingPath, string fileName, string contents)
	{
		string filePath = FileSystem.Path.Combine(missingPath, fileName);

		void Act()
		{
			FileSystem.File.AppendAllText(filePath, contents);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_MissingFile_ShouldCreateFile(
		string path, string contents)
	{
		FileSystem.File.AppendAllText(path, contents);

		await That(FileSystem).HasFile(path).WithContent(contents);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_MissingFile_ShouldCreateFileWithByteOrderMark(
		string path)
	{
		byte[] expectedBytes = [255, 254, 0, 0, 65, 0, 0, 0, 65, 0, 0, 0];

		FileSystem.File.AppendAllText(path, "AA", Encoding.UTF32);

		await That(FileSystem).HasFile(path).WithContent(expectedBytes);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_ShouldAdjustTimes(string path, string contents)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.File.WriteAllText(path, "foo");
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);
		DateTime updateTime = TimeSystem.DateTime.UtcNow;

		FileSystem.File.AppendAllText(path, contents);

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
	public async Task AppendAllText_ShouldNotEndWithNewline(string path)
	{
		string contents = "foo";

		FileSystem.File.AppendAllText(path, contents);

		await That(FileSystem).HasFile(path).WithContent(contents);
	}

	[Test]
	[AutoArguments]
	public async Task
		AppendAllText_WhenDirectoryWithSameNameExists_ShouldThrowUnauthorizedAccessException(
			string path)
	{
		FileSystem.Directory.CreateDirectory(path);

		void Act()
		{
			FileSystem.File.AppendAllText(path, null);
		}

		await That(Act).Throws<UnauthorizedAccessException>()
			.WithHResult(-2147024891);
		await That(FileSystem.Directory.Exists(path)).IsTrue();
		await That(FileSystem.File.Exists(path)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_WhenFileIsHidden_ShouldNotThrowException(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, "some content");
		FileSystem.File.SetAttributes(path, FileAttributes.Hidden);

		void Act()
		{
			FileSystem.File.AppendAllText(path, contents);
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_WhenFileIsReadOnly_ShouldThrowUnauthorizedAccessException(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, "foo");
		FileSystem.File.SetAttributes(path, FileAttributes.ReadOnly);

		void Act()
		{
			FileSystem.File.AppendAllText(path, contents);
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
		await That(FileSystem.File.ReadAllText(path)).IsEqualTo("foo");
	}

	[Test]
	[MethodDataSource(typeof(TestData), nameof(TestData.GetEncodingDifference))]
	public async Task AppendAllText_WithDifferentEncoding_ShouldNotReturnWrittenText(
		string contents, Encoding writeEncoding, Encoding readEncoding)
	{
		string path = new Fixture().Create<string>();
		FileSystem.File.AppendAllText(path, contents, writeEncoding);

		string[] result = FileSystem.File.ReadAllLines(path, readEncoding);

		await That(result).IsNotEqualTo([contents]);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_WithoutEncoding_ShouldUseUtf8(
		string path)
	{
		string contents = "breuß";

		FileSystem.File.AppendAllText(path, contents);

		byte[] bytes = FileSystem.File.ReadAllBytes(path);
		await That(bytes.Length).IsEqualTo(6);
	}

#if FEATURE_FILE_SPAN
	[Test]
	[AutoArguments]
	public async Task AppendAllText_Span_ExistingFile_ShouldAppendLinesToFile(
		string path, string previousContents, string contents)
	{
		FileSystem.File.AppendAllText(path, previousContents);

		FileSystem.File.AppendAllText(path, contents.AsSpan());

		await That(FileSystem).HasFile(path).WithContent(previousContents + contents);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_Span_MissingDirectory_ShouldThrowDirectoryNotFoundException(
		string missingPath, string fileName, string contents)
	{
		string filePath = FileSystem.Path.Combine(missingPath, fileName);

		void Act()
		{
			FileSystem.File.AppendAllText(filePath, contents.AsSpan());
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_Span_MissingFile_ShouldCreateFile(
		string path, string contents)
	{
		FileSystem.File.AppendAllText(path, contents.AsSpan());

		await That(FileSystem).HasFile(path).WithContent(contents);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_Span_MissingFile_ShouldCreateFileWithByteOrderMark(
		string path)
	{
		byte[] expectedBytes = [255, 254, 0, 0, 65, 0, 0, 0, 65, 0, 0, 0];

		FileSystem.File.AppendAllText(path, "AA".AsSpan(), Encoding.UTF32);

		await That(FileSystem).HasFile(path).WithContent(expectedBytes);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_Span_ShouldAdjustTimes(string path, string contents)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.File.WriteAllText(path, "foo");
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);
		DateTime updateTime = TimeSystem.DateTime.UtcNow;

		FileSystem.File.AppendAllText(path, contents.AsSpan());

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
	public async Task AppendAllText_Span_ShouldNotEndWithNewline(string path)
	{
		string contents = "foo";

		FileSystem.File.AppendAllText(path, contents.AsSpan());

		await That(FileSystem).HasFile(path).WithContent(contents);
	}

	[Test]
	[AutoArguments]
	public async Task
		AppendAllText_Span_WhenDirectoryWithSameNameExists_ShouldThrowUnauthorizedAccessException(
			string path)
	{
		FileSystem.Directory.CreateDirectory(path);

		void Act()
		{
			FileSystem.File.AppendAllText(path, "".AsSpan());
		}

		await That(Act).Throws<UnauthorizedAccessException>().WithHResult(-2147024891);
		await That(FileSystem.Directory.Exists(path)).IsTrue();
		await That(FileSystem.File.Exists(path)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_Span_WhenFileIsHidden_ShouldNotThrowException(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, "some content");
		FileSystem.File.SetAttributes(path, FileAttributes.Hidden);

		void Act()
		{
			FileSystem.File.AppendAllText(path, contents.AsSpan());
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[MethodDataSource(typeof(TestData), nameof(TestData.GetEncodingDifference))]
	public async Task AppendAllText_Span_WithDifferentEncoding_ShouldNotReturnWrittenText(
		string contents, Encoding writeEncoding, Encoding readEncoding)
	{
		string path = new Fixture().Create<string>();
		FileSystem.File.AppendAllText(path, contents.AsSpan(), writeEncoding);

		string[] result = FileSystem.File.ReadAllLines(path, readEncoding);

		await That(result).IsNotEqualTo([contents]);
	}

	[Test]
	[AutoArguments]
	public async Task AppendAllText_Span_WithoutEncoding_ShouldUseUtf8(
		string path)
	{
		string contents = "breuß";

		FileSystem.File.AppendAllText(path, contents.AsSpan());

		byte[] bytes = FileSystem.File.ReadAllBytes(path);
		await That(bytes.Length).IsEqualTo(6);
	}
#endif

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task AppendAllText_SymbolicLink_ShouldAppendToTarget(
		string path, string pathToTarget, string previousContents, string contents)
	{
		FileSystem.File.WriteAllText(pathToTarget, previousContents);
		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		FileSystem.File.AppendAllText(path, contents);

		await That(FileSystem.File.ReadAllText(pathToTarget)).IsEqualTo(previousContents + contents);
	}
#endif
}
