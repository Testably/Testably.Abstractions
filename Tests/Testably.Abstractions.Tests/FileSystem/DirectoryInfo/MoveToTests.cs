using System.IO;
using Testably.Abstractions.Testing.Initializer;

namespace Testably.Abstractions.Tests.FileSystem.DirectoryInfo;

[FileSystemTests]
public class MoveToTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task MoveTo_SourceDoesNotExist_ShouldThrowDirectoryNotFoundException(
		string source, string destination)
	{
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(source);

		void Act()
		{
			sut.MoveTo(destination);
		}

		await That(Act).Throws<DirectoryNotFoundException>().WithHResult(-2147024893);
		await That(FileSystem.Directory.Exists(destination)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_ShouldMoveDirectoryWithContent(string source, string destination)
	{
		IFileSystemDirectoryInitializer<IFileSystem> initialized =
			FileSystem.Initialize()
				.WithSubdirectory(source).Initialized(s => s
					.WithAFile()
					.WithASubdirectory().Initialized(t => t
						.WithAFile()
						.WithASubdirectory()));
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(source);

		sut.MoveTo(destination);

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
	public async Task MoveTo_ShouldUpdatePropertiesOfDirectoryInfo(
		string source, string destination)
	{
		FileSystem.Initialize()
			.WithSubdirectory(source).Initialized(s => s
				.WithAFile()
				.WithASubdirectory().Initialized(t => t
					.WithAFile()
					.WithASubdirectory()));
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(source);

		sut.MoveTo(destination);

		await That(sut.FullName.TrimEnd(FileSystem.Path.DirectorySeparatorChar))
			.IsEqualTo(FileSystem.Path.GetFullPath(destination));
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_WithLockedFile_ShouldMoveDirectory_NotOnWindows(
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
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(source);
		using FileSystemStream stream = FileSystem.File.Open(initialized[3].FullName,
			FileMode.Open,
			FileAccess.Read,
			FileShare.Read);

		void Act()
		{
			sut.MoveTo(destination);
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
	public async Task MoveTo_WithLockedFile_ShouldThrowIOException_AndNotMoveDirectory_OnWindows(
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
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(source);
		using FileSystemStream stream = FileSystem.File.Open(initialized[3].FullName,
			FileMode.Open,
			FileAccess.Read,
			FileShare.Read);

		void Act()
		{
			sut.MoveTo(destination);
		}

		if (Test.IsNetFramework)
		{
			// On .NET Framework the HResult is "-2146232800", but only in `DirectoryInfo.MoveTo` (not in `Directory.Move`)
			// This peculiar deviation is not supported by the FileSystemMock.
			await That(Act).Throws<IOException>();
		}
		else
		{
			await That(Act).Throws<IOException>().WithHResult(-2147024891);
		}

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
	public async Task MoveTo_WithReadOnlyFile_ShouldMoveDirectoryWithContent(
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
		IDirectoryInfo sut = FileSystem.DirectoryInfo.New(source);

		sut.MoveTo(destination);

		await That(FileSystem.Directory.Exists(source)).IsFalse();
		await That(FileSystem.Directory.Exists(destination)).IsTrue();
		IDirectoryInfo destinationDirectory =
			FileSystem.DirectoryInfo.New(destination);
		await That(destinationDirectory.GetFiles(initialized[1].Name)).HasSingle();
		await That(destinationDirectory.GetDirectories(initialized[2].Name)).HasSingle();
		await That(destinationDirectory.GetFiles(initialized[3].Name, SearchOption.AllDirectories))
			.HasSingle().Which.Whose(x => x.Attributes, it => it.HasFlag(FileAttributes.ReadOnly));
		await That(
				destinationDirectory.GetDirectories(initialized[4].Name,
					SearchOption.AllDirectories))
			.HasSingle();
	}

	[Test]
	public async Task MoveTo_CurrentDirectory_ShouldThrowIOException_OnWindows()
	{
		// Arrange
		string directory = FileSystem.Directory.GetCurrentDirectory();
		string newPath = FileSystem.Path.GetFullPath("../new");

		// Act
		void Act()
		{
			FileSystem.DirectoryInfo.New(directory).MoveTo(newPath);
		}

		// Assert
		await That(Act).ThrowsExactly<IOException>().OnlyIf(Test.RunsOnWindows).Which.HasMessage(
			"The process cannot access the file because it is being used by another process."
		);
	}

	[Test]
	[AutoArguments]
	public async Task MoveTo_NestedCurrentDirectory_ShouldThrowIOException_OnWindows(string nested)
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
			FileSystem.DirectoryInfo.New(directory).MoveTo(newPath);
		}

		try
		{
			// Assert
			await That(Act).ThrowsExactly<IOException>().OnlyIf(Test.RunsOnWindows).Which
				.HasMessage($"Access to the path '*{directory}' is denied.").AsWildcard();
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
			FileSystem.DirectoryInfo.New(directory).MoveTo(moveTarget);
		}

		// Assert
		await That(Act).DoesNotThrow();

		await That(FileSystem.Directory.Exists(directory)).IsFalse();
		await That(FileSystem.Directory.Exists(nextTo)).IsTrue();
	}
}
