using System.IO;
using System.Linq;
using System.Threading;
using Testably.Abstractions.Testing.Initializer;

namespace Testably.Abstractions.Tests.FileSystem.Directory;

[FileSystemTests]
public class MoveTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Move_CaseOnlyChange_ShouldMoveDirectoryWithContent(string path)
	{
		Skip.If(Test.IsNetFramework);

		string source = path.ToLowerInvariant();
		string destination = path.ToUpperInvariant();
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()
						.WithASubdirectory()));

		FileSystem.Directory.Move(source, destination);

		await That(FileSystem.Directory.Exists(source)).IsEqualTo(!Test.RunsOnLinux);
		await That(FileSystem.Directory.Exists(destination)).IsTrue();
		await That(FileSystem.Directory.GetDirectories(".")).HasSingle()
			.Matching(d => d.Contains(destination, StringComparison.Ordinal));
		await That(FileSystem.Directory.GetFiles(destination, initialized[1].Name)).HasSingle();
		await That(FileSystem.Directory.GetDirectories(destination, initialized[2].Name))
			.HasSingle();
		await That(FileSystem.Directory.GetFiles(destination, initialized[3].Name,
			SearchOption.AllDirectories)).HasSingle();
		await That(FileSystem.Directory.GetDirectories(destination, initialized[4].Name,
			SearchOption.AllDirectories)).HasSingle();
	}

	[Test]
	[AutoArguments]
	public async Task Move_CaseOnlyChange_ShouldThrowIOException_OnNetFramework(string path)
	{
		Skip.IfNot(Test.IsNetFramework);

		string source = path.ToLowerInvariant();
		string destination = path.ToUpperInvariant();
		FileSystem.Initialize()
			.WithSubdirectory(source);

		void Act()
		{
			FileSystem.Directory.Move(source, destination);
		}

		await That(Act).Throws<IOException>().WithHResult(-2146232800);
	}

	[Test]
	[AutoArguments]
	public async Task Move_DestinationDoesNotExist_ShouldThrowDirectoryNotFoundException(
		string source)
	{
		FileSystem.InitializeIn(source)
			.WithAFile();
		string destination = FileTestHelper.RootDrive(Test, "not-existing/path");

		void Act()
		{
			FileSystem.Directory.Move(source, destination);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893);
	}

	[Test]
	[AutoArguments]
	public async Task Move_IntoNestedSubdirectoryOfItself_ShouldThrowIOException_AndNotMoveAnything(
		string source, string destinationName)
	{
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()));
		string destination = FileSystem.Path.Combine(initialized[2].FullName, destinationName);

		void Act()
		{
			FileSystem.Directory.Move(source, destination);
		}

		await That(Act).ThrowsExactly<IOException>()
			.WithHResult(Test.RunsOnWindows ? -2147024891 : 22);
		await That(FileSystem.Directory.Exists(destination)).IsFalse();
		await That(FileSystem.Directory.GetFileSystemEntries(source, "*", SearchOption.AllDirectories))
			.HasCount(3).Because("the move is rejected before any entry is moved");
	}

	[Test]
	[AutoArguments]
	public async Task Move_IntoOwnExistingSubdirectory_ShouldThrowIOException_AndNotMoveAnything(
		string source)
	{
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()));
		string destination = initialized[2].FullName;

		void Act()
		{
			FileSystem.Directory.Move(source, destination);
		}

		await That(Act).ThrowsExactly<IOException>()
			.WithHResult(Test.RunsOnWindows ? -2147024809 : -2146232800)
			.Because(".NET on Unix checks for an existing destination before it renames the directory");
		await That(FileSystem.Directory.GetFileSystemEntries(source, "*", SearchOption.AllDirectories))
			.HasCount(3).Because("the move is rejected before any entry is moved");
	}

	[Test]
	[AutoArguments]
	public async Task Move_IntoOwnSubdirectory_ShouldThrowIOException_AndNotMoveAnything(
		string source, string destinationName)
	{
		FileSystem.Initialize()
			.WithSubdirectory(source).Initialized(s => s
				.WithAFile()
				.WithASubdirectory().Initialized(t => t
					.WithAFile()));
		string destination = FileSystem.Path.Combine(source, destinationName);

		void Act()
		{
			FileSystem.Directory.Move(source, destination);
		}

		await That(Act).ThrowsExactly<IOException>()
			.WithHResult(Test.RunsOnWindows ? -2147024809 : 22);
		await That(FileSystem.Directory.Exists(destination)).IsFalse();
		await That(FileSystem.Directory.GetFileSystemEntries(source, "*", SearchOption.AllDirectories))
			.HasCount(3).Because("the move is rejected before any entry is moved");
	}

	[Test]
	[AutoArguments]
	public async Task Move_ShouldMoveAttributes(string source, string destination)
	{
		FileSystem.Initialize()
			.WithSubdirectory(source);
		FileSystem.DirectoryInfo.New(source).Attributes |= FileAttributes.System;
		FileAttributes expectedAttributes =
			FileSystem.DirectoryInfo.New(source).Attributes;

		FileSystem.Directory.Move(source, destination);

		await That(FileSystem.DirectoryInfo.New(destination).Attributes)
			.IsEqualTo(expectedAttributes);
	}

	[Test]
	[AutoArguments]
	public async Task Move_ShouldMoveDirectoryWithContent(string source, string destination)
	{
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()
						.WithASubdirectory()));

		FileSystem.Directory.Move(source, destination);

		await That(FileSystem.Directory.Exists(source)).IsFalse();
		await That(FileSystem.Directory.Exists(destination)).IsTrue();
		await That(FileSystem.Directory.GetFiles(destination, initialized[1].Name)).HasSingle();
		await That(FileSystem.Directory.GetDirectories(destination, initialized[2].Name))
			.HasSingle();
		await That(FileSystem.Directory.GetFiles(destination, initialized[3].Name,
			SearchOption.AllDirectories)).HasSingle();
		await That(FileSystem.Directory.GetDirectories(destination, initialized[4].Name,
			SearchOption.AllDirectories)).HasSingle();
	}

	[Test]
	[AutoArguments]
	public async Task Move_ShouldNotAdjustTimes(string source, string destination)
	{
		SkipIfLongRunningTestsShouldBeSkipped();

		DateTime creationTimeStart = TimeSystem.DateTime.UtcNow;
		FileSystem.Initialize()
			.WithSubdirectory(source).Initialized(s => s
				.WithAFile()
				.WithASubdirectory().Initialized(t => t
					.WithAFile()
					.WithASubdirectory()));
		DateTime creationTimeEnd = TimeSystem.DateTime.UtcNow;
		TimeSystem.Thread.Sleep(FileTestHelper.AdjustTimesDelay);

		FileSystem.Directory.Move(source, destination);

		DateTime creationTime = FileSystem.Directory.GetCreationTimeUtc(destination);
		DateTime lastAccessTime = FileSystem.Directory.GetLastAccessTimeUtc(destination);
		DateTime lastWriteTime = FileSystem.Directory.GetLastWriteTimeUtc(destination);

		if (Test.RunsOnWindows)
		{
			await That(creationTime).IsBetween(creationTimeStart).And(creationTimeEnd)
				.Within(TimeComparison.Tolerance);
		}

		await That(lastAccessTime).IsBetween(creationTimeStart).And(creationTimeEnd)
			.Within(TimeComparison.Tolerance);
		await That(lastWriteTime).IsBetween(creationTimeStart).And(creationTimeEnd)
			.Within(TimeComparison.Tolerance);
	}

	[Test]
	[AutoArguments]
	public async Task Move_SourceAndDestinationIdentical_ShouldThrowIOException(string path)
	{
		FileSystem.Initialize()
			.WithSubdirectory(path);

		void Act()
		{
			FileSystem.Directory.Move(path, path);
		}

		await That(Act).Throws<IOException>().WithHResult(-2146232800);
	}

	[Test]
	[AutoArguments]
	public async Task Move_WithLockedFile_ShouldStillMoveDirectory_NotOnWindows(
		string source, string destination)
	{
		Skip.If(Test.RunsOnWindows);

		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()
						.WithASubdirectory()));
		using FileSystemStream stream = FileSystem.File.Open(initialized[3].FullName,
			FileMode.Open,
			FileAccess.Read,
			FileShare.Read);

		void Act()
		{
			FileSystem.Directory.Move(source, destination);
		}

		await That(Act).DoesNotThrow();
		await That(FileSystem.Directory.Exists(source)).IsFalse();
		await That(FileSystem.Directory.Exists(destination)).IsTrue();
		IDirectoryInfo destinationDirectory =
			FileSystem.DirectoryInfo.New(destination);
		await That(destinationDirectory.GetFiles(initialized[1].Name)).HasSingle();
		await That(destinationDirectory.GetDirectories(initialized[2].Name)).HasSingle();
		await That(destinationDirectory.GetFiles(initialized[3].Name, SearchOption.AllDirectories))
			.HasSingle();
		await That(
				destinationDirectory.GetDirectories(initialized[4].Name,
					SearchOption.AllDirectories))
			.HasSingle();
	}

	[Test]
	[AutoArguments]
	public async Task Move_WithLockedFile_ShouldThrowIOException_AndNotMoveDirectoryAtAll_OnWindows(
		string source, string destination)
	{
		Skip.IfNot(Test.RunsOnWindows);

		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()
						.WithASubdirectory()));
		using FileSystemStream stream = FileSystem.File.Open(initialized[3].FullName,
			FileMode.Open,
			FileAccess.Read,
			FileShare.Read);

		void Act()
		{
			FileSystem.Directory.Move(source, destination);
		}

		await That(Act).Throws<IOException>().WithHResult(-2147024891);
		await That(FileSystem.Directory.Exists(source)).IsTrue();
		await That(FileSystem.Directory.Exists(destination)).IsFalse();
		IDirectoryInfo sourceDirectory =
			FileSystem.DirectoryInfo.New(source);
		await That(sourceDirectory.GetFiles(initialized[1].Name)).HasSingle();
		await That(sourceDirectory.GetDirectories(initialized[2].Name)).HasSingle();
		await That(sourceDirectory.GetFiles(initialized[3].Name, SearchOption.AllDirectories))
			.HasSingle();
		await That(sourceDirectory.GetDirectories(initialized[4].Name, SearchOption.AllDirectories))
			.HasSingle();
	}

	[Test]
	[AutoArguments]
	public async Task Move_WithReadOnlyFile_ShouldMoveDirectoryWithContent(
		string source, string destination)
	{
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()
						.WithASubdirectory()));
		initialized[3].Attributes = FileAttributes.ReadOnly;

		FileSystem.Directory.Move(source, destination);

		await That(FileSystem.Directory.Exists(source)).IsFalse();
		await That(FileSystem.Directory.Exists(destination)).IsTrue();
		IDirectoryInfo destinationDirectory =
			FileSystem.DirectoryInfo.New(destination);
		await That(destinationDirectory.GetFiles(initialized[1].Name)).HasSingle();
		await That(destinationDirectory.GetDirectories(initialized[2].Name)).HasSingle();
		await That(destinationDirectory.GetFiles(initialized[3].Name, SearchOption.AllDirectories))
			.HasSingle().Which.Whose(x => x.Attributes, a => a.HasFlag(FileAttributes.ReadOnly));
		await That(
				destinationDirectory.GetDirectories(initialized[4].Name,
					SearchOption.AllDirectories))
			.HasSingle();
	}

	[Test]
	public async Task Move_CurrentDirectory_ShouldThrowIOException_OnWindows()
	{
		// Arrange
		string directory = FileSystem.Directory.GetCurrentDirectory();
		string newPath = FileSystem.Path.GetFullPath("../new");

		// Act
		void Act()
		{
			FileSystem.Directory.Move(directory, newPath);
		}

		// Assert
		await That(Act).ThrowsExactly<IOException>().OnlyIf(Test.RunsOnWindows).Which.HasMessage(
			"The process cannot access the file because it is being used by another process."
		);
	}

	[Test]
	[AutoArguments]
	public async Task Move_NestedCurrentDirectory_ShouldThrowIOException_OnWindows(string nested)
	{
		// Arrange
		string directory = FileSystem.Directory.GetCurrentDirectory();
		string newPath = FileSystem.Path.GetFullPath("../new");

		string nestedDirectory = FileSystem.Path.Combine(directory, nested);
		FileSystem.Directory.CreateDirectory(nestedDirectory);
		FileSystem.Directory.SetCurrentDirectory(nestedDirectory);

		// Act
		void Act()
		{
			FileSystem.Directory.Move(directory, newPath);
		}

		// Assert
		try
		{
			await That(Act).ThrowsExactly<IOException>().OnlyIf(Test.RunsOnWindows).Which
				.HasMessage($"Access to the path '{directory}' is denied.");
		}
		finally
		{
			if (Test.RunsOnWindows)
			{
				// Cleanup
				FileSystem.Directory.SetCurrentDirectory(BasePath);
			}
		}
	}

	[Test]
	[Arguments("next")]
	[Arguments("next", "sub")]
	public async Task Move_DirNextToCurrentDirectory_ShouldNotThrow(params string[] paths)
	{
		// Arrange
		string directory = FileSystem.Directory.GetCurrentDirectory();
		// Intended missing separator, we want to test that the handle does not affect similar paths
		string nextTo = directory + FileSystem.Path.Combine(paths);
		string moveTarget = FileSystem.Path.Combine(nextTo, "move-target");

		FileSystem.Directory.CreateDirectory(nextTo);
		FileSystem.Directory.SetCurrentDirectory(nextTo);

		// Act
		void Act()
		{
			FileSystem.Directory.Move(directory, moveTarget);
		}

		// Assert
		await That(Act).DoesNotThrow();

		await That(FileSystem.Directory.Exists(directory)).IsFalse();
		await That(FileSystem.Directory.Exists(nextTo)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task Move_DestinationBelowFile_ShouldThrowAndNotMove(
		string source, string file, string destinationName)
	{
		FileSystem.Directory.CreateDirectory(source);
		FileSystem.File.WriteAllText(file, "foo");

		void Act()
		{
			FileSystem.Directory.Move(source, FileSystem.Path.Combine(file, destinationName));
		}

		if (Test.RunsOnWindows)
		{
			IOException exception = await That(Act).Throws<IOException>();
			await That(exception.HResult).IsOneOf(-2147024809, -2147024893)
				.Because("Windows reports ERROR_INVALID_PARAMETER or ERROR_PATH_NOT_FOUND depending on the system");
		}
		else
		{
			await That(Act).ThrowsExactly<IOException>()
				.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(source)}'").And
				.WithHResult(-2146232800)
				.Because("Unix maps ENOTDIR from rename to an IOException naming the source");
		}

		await That(FileSystem.Directory.Exists(source)).IsTrue();
	}

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task Move_DestinationBelowDirectorySymbolicLinkToFile_ShouldThrowAndNotMove(
		string source, string link, string targetFile, string destinationName)
	{
		FileSystem.Directory.CreateDirectory(source);
		FileSystem.File.WriteAllText(targetFile, "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetFile);

		void Act()
		{
			FileSystem.Directory.Move(source, FileSystem.Path.Combine(link, destinationName));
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
			await That(Act).ThrowsExactly<IOException>()
				.WithMessage().Containing($"'{FileSystem.Path.GetFullPath(source)}'").And
				.WithHResult(-2146232800)
				.Because("Unix maps ENOTDIR from rename to an IOException naming the source");
		}

		await That(FileSystem.Directory.Exists(source)).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task Move_DirectorySymbolicLink_ShouldMoveLinkItself(
		string link, string destination, string targetDirectory, string fileName)
	{
		FileSystem.Directory.CreateDirectory(targetDirectory);
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, fileName), "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);

		FileSystem.Directory.Move(link, destination);

		await That(FileSystem.Directory.Exists(link)).IsFalse();
		await That(FileSystem.DirectoryInfo.New(destination).LinkTarget).IsEqualTo(targetDirectory);
		await That(FileSystem.File.Exists(FileSystem.Path.Combine(targetDirectory, fileName))).IsTrue();
		await That(FileSystem.File.Exists(FileSystem.Path.Combine(destination, fileName))).IsTrue();
	}

	[Test]
	[AutoArguments]
	public async Task Move_SubdirectoryBelowDirectorySymbolicLink_ShouldMoveInTarget(
		string link, string targetDirectory, string source, string destination, string fileName)
	{
		FileSystem.Directory.CreateDirectory(FileSystem.Path.Combine(targetDirectory, source));
		FileSystem.File.WriteAllText(FileSystem.Path.Combine(targetDirectory, source, fileName), "foo");
		FileSystem.Directory.CreateSymbolicLink(link, targetDirectory);

		FileSystem.Directory.Move(FileSystem.Path.Combine(link, source),
			FileSystem.Path.Combine(link, destination));

		await That(FileSystem.Directory.Exists(FileSystem.Path.Combine(targetDirectory, source))).IsFalse();
		await That(FileSystem.File.Exists(
			FileSystem.Path.Combine(targetDirectory, destination, fileName))).IsTrue();
	}
#endif

	[Test]
	[AutoArguments]
	public async Task Move_ToOtherDirectory_ShouldNeverShowChildrenHalfMoved(
		string sourceParent, string destinationParent)
	{
		FileSystem.Directory.CreateDirectory(sourceParent);
		FileSystem.Directory.CreateDirectory(destinationParent);

		(int both, int neither) = await ObserveMoves(sourceParent, destinationParent);

		await That(both).IsEqualTo(0)
			.Because("the children move with their directory in a single rename");
		await That(neither).IsEqualTo(0)
			.Because("the children move with their directory in a single rename");
	}

	[Test]
	[AutoArguments]
	public async Task Move_ToOtherVolume_ShouldThrowIOException_AndNotMoveAnything(
		string name, string fileName)
	{
		string otherVolume = CreateDirectoryOnOtherVolume();
		string destination = FileSystem.Path.Combine(otherVolume, name);
		FileSystem.Initialize()
			.WithSubdirectory(name).Initialized(s => s
				.WithFile(fileName));

		void Act()
		{
			FileSystem.Directory.Move(name, destination);
		}

		await That(Act).Throws<IOException>()
			.WithHResult(Test.RunsOnWindows ? -2146232800 : 18);
		await That(FileSystem).HasFile(FileSystem.Path.Combine(name, fileName));
		await That(FileSystem.Directory.Exists(destination)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Move_WithinDirectory_ShouldNeverShowChildrenHalfMoved(string parent)
	{
		FileSystem.Directory.CreateDirectory(parent);

		(int both, int neither) = await ObserveMoves(parent, parent);

		await That(both).IsEqualTo(0)
			.Because("the children move with their directory in a single rename");
		await That(neither).IsEqualTo(0)
			.Because("the children move with their directory in a single rename");
	}

	/// <summary>
	///     Moves fresh directories with children from <paramref name="sourceParent" /> to
	///     <paramref name="destinationParent" /> while a concurrent reader counts how often it sees some children at the old
	///     and some at the new place ("both"), or a child at neither place, and stops early once it saw one of them.
	/// </summary>
	private async Task<(int Both, int Neither)> ObserveMoves(string sourceParent,
		string destinationParent)
	{
		const int moves = 300;
		const int children = 10;
		using CancellationTokenSource stopReader = new();
		using ManualResetEventSlim readerStarted = new();
		CancellationToken stopToken = stopReader.Token;
		int current = -1;
		int checks = 0;
		int both = 0;
		int neither = 0;

		// Every move uses fresh names, so a child never comes back to the old place and never leaves the new one.
		// Reading them in this order therefore only counts states that really existed at the second read.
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
				if (CountChildren(GetDestinationPath(i)) > 0 && CountChildren(GetSourcePath(i)) > 0)
				{
					Interlocked.Increment(ref both);
				}

				if (CountChildren(GetSourcePath(i)) == 0 && CountChildren(GetDestinationPath(i)) < children)
				{
					Interlocked.Increment(ref neither);
				}
			}
		}, CancellationToken);

		try
		{
			// On a busy thread pool the mock can finish all moves before the reader ran once.
			readerStarted.Wait(CancellationToken);
			for (int i = 0;
			     i < moves && Volatile.Read(ref both) == 0 && Volatile.Read(ref neither) == 0;
			     i++)
			{
				FileSystem.Directory.CreateDirectory(GetSourcePath(i));
				for (int c = 0; c < children; c++)
				{
					FileSystem.File.WriteAllText(FileSystem.Path.Combine(GetSourcePath(i), $"child-{c}"), "x");
				}

				Volatile.Write(ref current, i);
				int index = i;
				RetryWhileLocked(() => FileSystem.Directory.Move(GetSourcePath(index), GetDestinationPath(index)));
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
			return FileSystem.Path.Combine(sourceParent, $"source-{i}");
		}

		string GetDestinationPath(int i)
		{
			return FileSystem.Path.Combine(destinationParent, $"destination-{i}");
		}

		int CountChildren(string directory)
		{
			return Enumerable.Range(0, children)
				.Count(c => FileSystem.File.Exists(FileSystem.Path.Combine(directory, $"child-{c}"))
				);
		}
	}
}
