using System.IO;
using System.Linq;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.File;

[FileSystemTests]
public class MoveTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Move_CaseOnlyChange_ShouldMoveFileWithContent(
		string name, string contents)
	{
		string sourceName = name.ToLowerInvariant();
		string destinationName = name.ToUpperInvariant();
		FileSystem.File.WriteAllText(sourceName, contents);

		FileSystem.File.Move(sourceName, destinationName);

		if (Test.RunsOnLinux)
		{
			// sourceName and destinationName are considered different only on Linux
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
		}

		await That(FileSystem).HasFile(destinationName).WithContent(contents);
		await That(FileSystem.Directory.GetFiles(".")).HasSingle()
			.Matching(d => d.Contains(destinationName, StringComparison.Ordinal));
	}

	[Test]
	[AutoArguments]
	public async Task
		Move_DestinationDirectoryDoesNotExist_ShouldThrowDirectoryNotFoundException(
			string source)
	{
		FileSystem.Initialize()
			.WithFile(source);
		string destination = FileTestHelper.RootDrive(Test, "not-existing/path");

		void Act()
		{
			FileSystem.File.Move(source, destination);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893);
	}

	[Test]
	[AutoArguments]
	public async Task Move_DestinationExists_ShouldThrowIOException_AndNotMoveFile(
		string sourceName,
		string destinationName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);

		void Act()
		{
			FileSystem.File.Move(sourceName, destinationName);
		}

		await That(Act).Throws<IOException>().WithHResult(Test.RunsOnWindows ? -2147024713 : 17);

		await That(FileSystem).HasFile(sourceName).WithContent(sourceContents);
		await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
	}

#if FEATURE_FILE_MOVETO_OVERWRITE
	[Test]
	[AutoArguments]
	public async Task Move_DestinationExists_WithOverwrite_ShouldOverwriteDestination(
		string sourceName,
		string destinationName,
		string sourceContents,
		string destinationContents)
	{
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(destinationName, destinationContents);

		FileSystem.File.Move(sourceName, destinationName, true);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
	}

	[Test]
	[AutoArguments]
	public async Task Move_DestinationExistsWithOtherCasing_WithOverwrite_ShouldKeepTheSpellingOfThePlatform(
		string sourceName,
		string name,
		string sourceContents,
		string destinationContents)
	{
		string existingName = name.ToUpperInvariant();
		string destinationName = name.ToLowerInvariant();
		FileSystem.File.WriteAllText(sourceName, sourceContents);
		FileSystem.File.WriteAllText(existingName, destinationContents);

		RetryWhileLocked(() => FileSystem.File.Move(sourceName, destinationName, true));

		string?[] files = FileSystem.Directory.GetFiles(".").Select(FileSystem.Path.GetFileName).ToArray();
		if (Test.RunsOnLinux)
		{
			await That(files).IsEqualTo([existingName, destinationName]).InAnyOrder()
				.Because("Linux compares names case-sensitively, so the moved file is stored next to the existing one");
		}
		else if (Test.RunsOnMac)
		{
			await That(files).IsEqualTo([existingName])
				.Because("macOS keeps the name of the replaced file");
		}
		else
		{
			await That(files).IsEqualTo([destinationName])
				.Because("Windows stores the name of the moved file");
		}

		await That(FileSystem).HasFile(destinationName).WithContent(sourceContents);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task Move_ReadOnly_ShouldMoveFile(
		string sourceName, string destinationName, string contents)
	{
		FileSystem.File.WriteAllText(sourceName, contents);
		FileSystem.File.SetAttributes(sourceName, FileAttributes.ReadOnly);

		FileSystem.File.Move(sourceName, destinationName);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WithContent(contents);
		await That(FileSystem.File.GetAttributes(destinationName)).HasFlag(FileAttributes.ReadOnly);
	}

	[Test]
	[AutoArguments]
	public async Task Move_ShouldMoveFileWithContent(
		string sourceName, string destinationName, string contents)
	{
		FileSystem.File.WriteAllText(sourceName, contents);

		FileSystem.File.Move(sourceName, destinationName);

		await That(FileSystem.File.Exists(sourceName)).IsFalse();
		await That(FileSystem).HasFile(destinationName).WithContent(contents);
	}

	[Test]
	[AutoArguments]
	public async Task Move_ShouldNotAdjustTimes(string source, string destination)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.File.WriteAllText(source, "foo");
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);

		FileSystem.File.Move(source, destination);

		DateTime creationTime = FileSystem.File.GetCreationTimeUtc(destination);
		DateTime lastAccessTime = FileSystem.File.GetLastAccessTimeUtc(destination);
		DateTime lastWriteTime = FileSystem.File.GetLastWriteTimeUtc(destination);

		await That(creationTime).IsBetween(creationTimeStart).And(creationTimeEnd)
			.Within(TimeComparison.Tolerance);
		await That(lastAccessTime).IsBetween(creationTimeStart).And(creationTimeEnd)
			.Within(TimeComparison.Tolerance);
		await That(lastWriteTime).IsBetween(creationTimeStart).And(creationTimeEnd)
			.Within(TimeComparison.Tolerance);
	}

	[Test]
	[AutoArguments]
	public async Task Move_SourceAndDestinationIdentical_ShouldNotThrowException(string path)
	{
		FileSystem.Initialize()
			.WithFile(path);

		void Act()
		{
			FileSystem.File.Move(path, path);
		}

		await That(Act).DoesNotThrow();
	}

	[Test]
	[AutoArguments]
	public async Task Move_SourceDirectoryMissing_ShouldThrowFileNotFoundException(
		string missingDirectory,
		string sourceName,
		string destinationName)
	{
		string sourcePath = FileSystem.Path.Combine(missingDirectory, sourceName);

		void Act()
		{
			FileSystem.File.Move(sourcePath, destinationName);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(sourcePath)}'").And
			.WithHResult(-2147024894);
		await That(FileSystem.File.Exists(destinationName)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Move_SourceIsDirectory_DestinationExists_ShouldThrowFileNotFoundException(
		string sourceName,
		string destinationName,
		string destinationContents)
	{
		FileSystem.Directory.CreateDirectory(sourceName);
		FileSystem.File.WriteAllText(destinationName, destinationContents);

		void Act()
		{
			FileSystem.File.Move(sourceName, destinationName);
		}

		await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894);
		await That(FileSystem.Directory.Exists(sourceName)).IsTrue();
		await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
	}

#if FEATURE_FILE_MOVETO_OVERWRITE
	[Test]
	[AutoArguments]
	public async Task
		Move_SourceIsDirectory_DestinationExists_WithOverwrite_ShouldThrowFileNotFoundException(
			string sourceName,
			string destinationName,
			string destinationContents)
	{
		FileSystem.Directory.CreateDirectory(sourceName);
		FileSystem.File.WriteAllText(destinationName, destinationContents);

		void Act()
		{
			FileSystem.File.Move(sourceName, destinationName, true);
		}

		await That(Act).Throws<FileNotFoundException>().WithHResult(-2147024894);
		await That(FileSystem.Directory.Exists(sourceName)).IsTrue();
		await That(FileSystem).HasFile(destinationName).WithContent(destinationContents);
	}
#endif

	[Test]
	[AutoArguments(false)]
	[AutoArguments(true)]
	public async Task Move_SourceIsDirectory_ShouldThrowFileNotFoundException(
		bool withFileInSource,
		string sourceName,
		string destinationName,
		string fileName)
	{
		FileSystem.Directory.CreateDirectory(sourceName);
		string filePath = FileSystem.Path.Combine(sourceName, fileName);
		if (withFileInSource)
		{
			FileSystem.File.WriteAllText(filePath, "foo");
		}

		void Act()
		{
			FileSystem.File.Move(sourceName, destinationName);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(sourceName)}'").And
			.WithHResult(-2147024894);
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
	public async Task Move_SourceLocked_ShouldThrowIOException_OnWindows(
		FileAccess fileAccess,
		FileShare fileShare,
		string sourceName,
		string destinationName)
	{
		FileSystem.File.WriteAllText(sourceName, null);
		using FileSystemStream stream = FileSystem.File.Open(
			sourceName, FileMode.Open, fileAccess, fileShare);

		void Act()
		{
			FileSystem.File.Move(sourceName, destinationName);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).Throws<IOException>().WithHResult(-2147024864);
			await That(FileSystem.File.Exists(sourceName)).IsTrue();
			await That(FileSystem.File.Exists(destinationName)).IsFalse();
		}
		else
		{
			// https://github.com/dotnet/runtime/issues/52700
			await That(Act).DoesNotThrow();
			await That(FileSystem.File.Exists(sourceName)).IsFalse();
			await That(FileSystem.File.Exists(destinationName)).IsTrue();
		}
	}

	[Test]
	[AutoArguments]
	public async Task Move_SourceMissing_CopyToItself_ShouldThrowFileNotFoundException(
		string sourceName)
	{
		void Act()
		{
			FileSystem.File.Move(sourceName, sourceName);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(sourceName)}'").And
			.WithHResult(-2147024894);
	}

	[Test]
	[AutoArguments]
	public async Task Move_SourceMissing_ShouldThrowFileNotFoundException(
		string sourceName,
		string destinationName)
	{
		void Act()
		{
			FileSystem.File.Move(sourceName, destinationName);
		}

		await That(Act).Throws<FileNotFoundException>()
			.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(sourceName)}'").And
			.WithHResult(-2147024894);
		await That(FileSystem.File.Exists(destinationName)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Move_DestinationBelowFile_ShouldThrowAndNotMove(
		string sourceName, string file, string destinationName)
	{
		FileSystem.File.WriteAllText(sourceName, "foo");
		FileSystem.File.WriteAllText(file, "bar");

		void Act()
		{
			FileSystem.File.Move(sourceName, FileSystem.Path.Combine(file, destinationName));
		}

		if (Test.RunsOnWindows)
		{
			IOException exception = await That(Act).Throws<IOException>();
			await That(exception.HResult).IsOneOf(-2147024809, -2147024893)
				.Because("Windows reports ERROR_INVALID_PARAMETER or ERROR_PATH_NOT_FOUND depending on the system");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>()
				.WithHResult(-2147024893);
		}


		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("foo");
		await That(FileSystem.File.ReadAllText(file)).IsEqualTo("bar");
	}

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task Move_DestinationBelowDirectorySymbolicLinkToFile_ShouldThrowAndNotMove(
		string sourceName, string link, string targetFile, string destinationName)
	{
		FileSystem.File.WriteAllText(sourceName, "foo");
		FileSystem.File.WriteAllText(targetFile, "bar");
		FileSystem.Directory.CreateSymbolicLink(link, targetFile);
		string destination = FileSystem.Path.Combine(link, destinationName);

		void Act()
		{
			FileSystem.File.Move(sourceName, destination);
		}

		if (Test.RunsOnWindows)
		{
			await That(Act).ThrowsExactly<IOException>()
				.WithMessage("The parameter is incorrect.").And
				.WithHResult(-2147024809)
				.Because("Windows reports ERROR_INVALID_PARAMETER for a parent that is a directory link to a file");
		}
		else
		{
			await That(Act).Throws<DirectoryNotFoundException>()
				.WithHResult(-2147024893);
		}

		await That(FileSystem.File.ReadAllText(sourceName)).IsEqualTo("foo");
		await That(FileSystem.File.ReadAllText(targetFile)).IsEqualTo("bar");
	}

	[Test]
	[AutoArguments]
	public async Task Move_FromAndToDirectorySymbolicLink_ShouldMoveFileInTarget(
		string link, string targetDirectory, string sourceName, string destinationName)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, sourceName), "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);
		IFileInfo sut = FileSystem.FileInfo.New(FileSystem.Path.Combine(link, sourceName));

		sut.MoveTo(FileSystem.Path.Combine(link, destinationName));

		await That(sut.FullName).IsEqualTo(
			FileSystem.Path.GetFullPath(FileSystem.Path.Combine(link, destinationName)));
		await That(FileSystem.File.Exists(FileSystem.Path.Combine(targetDirectory, sourceName))).IsFalse();
		await That(FileSystem.File.ReadAllText(FileSystem.Path.Combine(targetDirectory, destinationName)))
			.IsEqualTo("foo");
	}
#endif

	[Test]
	[AutoArguments]
	public async Task Move_ToOtherDirectory_ShouldNeverShowBothOrNeitherFile(
		string sourceDirectory, string destinationDirectory)
	{
		FileSystem.Directory.CreateDirectory(sourceDirectory);
		FileSystem.Directory.CreateDirectory(destinationDirectory);

		(int both, int neither) = await ObserveMoves(sourceDirectory, destinationDirectory, false, 2000);

		await That(both).IsEqualTo(0).Because("a move on one volume is a single rename");
		await That(neither).IsEqualTo(0).Because("a move on one volume is a single rename");
	}

#if FEATURE_FILE_MOVETO_OVERWRITE
	[Test]
	[AutoArguments]
	public async Task Move_ToOtherDirectory_WithOverwrite_ShouldNeverShowBothOrNeitherFile(
		string sourceDirectory, string destinationDirectory)
	{
		FileSystem.Directory.CreateDirectory(sourceDirectory);
		FileSystem.Directory.CreateDirectory(destinationDirectory);

		(int both, int neither) = await ObserveMoves(sourceDirectory, destinationDirectory, true, 2000);

		await That(both).IsEqualTo(0).Because("a move on one volume is a single rename");
		await That(neither).IsEqualTo(0)
			.Because("a rename replaces the destination in one step");
	}
#endif

	[Test]
	[AutoArguments]
	public async Task Move_ToOtherVolume_ShouldMoveFileWithContent(string name, string contents)
	{
		string otherVolume = CreateDirectoryOnOtherVolume();
		string destination = FileSystem.Path.Combine(otherVolume, name);
		FileSystem.File.WriteAllText(name, contents);

		RetryWhileLocked(() => FileSystem.File.Move(name, destination));

		await That(FileSystem.File.Exists(name)).IsFalse();
		await That(FileSystem).HasFile(destination).WithContent(contents);
	}

	[Test]
	[AutoArguments]
	public async Task Move_ToOtherVolume_ShouldNeverShowNeitherFile(string sourceDirectory)
	{
		string otherVolume = CreateDirectoryOnOtherVolume();
		FileSystem.Directory.CreateDirectory(sourceDirectory);

		(_, int neither) = await ObserveMoves(sourceDirectory, otherVolume, false, 200);

		await That(neither).IsEqualTo(0)
			.Because("a move between volumes copies the file and only then deletes the source");
	}

#if FEATURE_FILE_MOVETO_OVERWRITE
	[Test]
	[AutoArguments]
	public async Task Move_ToOtherVolume_WithOverwrite_ShouldNeverShowNeitherFile(
		string sourceDirectory)
	{
		string otherVolume = CreateDirectoryOnOtherVolume();
		FileSystem.Directory.CreateDirectory(sourceDirectory);

		(_, int neither) = await ObserveMoves(sourceDirectory, otherVolume, true, 200);

		await That(neither).IsEqualTo(0)
			.Because("a move between volumes copies the file and only then deletes the source");
	}
#endif

	[Test]
	[AutoArguments]
	public async Task Move_WithinDirectory_ShouldNeverShowBothOrNeitherFile(string directory)
	{
		FileSystem.Directory.CreateDirectory(directory);

		(int both, int neither) = await ObserveMoves(directory, directory, false, 2000);

		await That(both).IsEqualTo(0).Because("a rename is a single step");
		await That(neither).IsEqualTo(0).Because("a rename is a single step");
	}

#if FEATURE_FILE_MOVETO_OVERWRITE
	[Test]
	[AutoArguments]
	public async Task Move_WithinDirectory_WithOverwrite_ShouldNeverShowBothOrNeitherFile(
		string directory)
	{
		FileSystem.Directory.CreateDirectory(directory);

		(int both, int neither) = await ObserveMoves(directory, directory, true, 2000);

		await That(both).IsEqualTo(0).Because("a rename is a single step");
		await That(neither).IsEqualTo(0)
			.Because("a rename replaces the destination in one step");
	}
#endif

	/// <summary>
	///     Moves fresh files from <paramref name="sourceDirectory" /> to <paramref name="destinationDirectory" /> while a
	///     concurrent reader counts how often it sees the source and the moved file at the same time ("both") or neither of
	///     them, and stops early once it saw neither.
	/// </summary>
	private async Task<(int Both, int Neither)> ObserveMoves(string sourceDirectory,
		string destinationDirectory, bool overwrite, int moves)
	{
		const string movedContent = "new";
		const string replacedContent = "o";
		using CancellationTokenSource stopReader = new();
		using ManualResetEventSlim readerStarted = new();
		CancellationToken stopToken = stopReader.Token;
		int current = -1;
		int checks = 0;
		int both = 0;
		int neither = 0;

		// Every move uses fresh names, so the source never comes back and the moved file never leaves. Reading them in
		// this order therefore only counts states that really existed at the second read.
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
				if (HasMovedFile(i) && FileSystem.File.Exists(GetSourcePath(i)))
				{
					both++;
				}

				if (!FileSystem.File.Exists(GetSourcePath(i)) && !HasMovedFile(i))
				{
					Interlocked.Increment(ref neither);
				}
			}
		}, CancellationToken);

		try
		{
			// On a busy thread pool the mock can finish all moves before the reader ran once.
			readerStarted.Wait(CancellationToken);
			for (int i = 0; i < moves && Volatile.Read(ref neither) == 0; i++)
			{
				FileSystem.File.WriteAllText(GetSourcePath(i), movedContent);
				if (overwrite)
				{
					FileSystem.File.WriteAllText(GetDestinationPath(i), replacedContent);
				}

				Volatile.Write(ref current, i);
				int index = i;
				RetryWhileLocked(() => MoveFile(GetSourcePath(index), GetDestinationPath(index), overwrite));
			}
		}
		finally
		{
			stopReader.Cancel();
			await reader;
		}

		await That(checks).IsGreaterThan(0);
		return (both, neither);

		string GetSourcePath(int i)
		{
			return FileSystem.Path.Combine(sourceDirectory, $"source-{i}");
		}

		string GetDestinationPath(int i)
		{
			return FileSystem.Path.Combine(destinationDirectory, $"destination-{i}");
		}

		// With overwrite the destination always exists, so only the length tells the moved file from the replaced one.
		bool HasMovedFile(int i)
		{
			IFileInfo destination = FileSystem.FileInfo.New(GetDestinationPath(i));
			return destination.Exists && destination.Length == movedContent.Length;
		}
	}

	private void MoveFile(string source, string destination, bool overwrite)
	{
#if FEATURE_FILE_MOVETO_OVERWRITE
		FileSystem.File.Move(source, destination, overwrite);
#else
		// Without the overload, only the tests that pass overwrite = false are compiled.
		FileSystem.File.Move(source, destination);
#endif
	}
}
