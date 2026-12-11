using System.IO;

namespace Testably.Abstractions.Testing.Tests.FileSystem;

public class FileInfoMockTests
{
	[Test]
	public async Task MoveTo_SourceIsDirectory_OtherDrive_ShouldThrowIOException_OnNetFramework()
	{
		Skip.IfNot(Test.IsNetFramework,
			"On .NET Core, FileInfo.MoveTo checks that the source is a file");

		MockFileSystem fileSystem = new();
		fileSystem.WithDrive("D");
		fileSystem.Directory.CreateDirectory(@"C:\source");
		fileSystem.File.WriteAllText(@"C:\source\file.txt", "foo");
		IFileInfo sut = fileSystem.FileInfo.New(@"C:\source");

		void Act()
		{
			sut.MoveTo(@"D:\target");
		}

		await That(Act).Throws<IOException>().WithHResult(-2147024879)
			.Because("Windows MoveFile cannot move a directory to another volume");
		await That(fileSystem.File.Exists(@"C:\source\file.txt")).IsTrue();
		await That(fileSystem.Directory.Exists(@"D:\target")).IsFalse();
	}
}
