using System.IO;
using System.Text;

namespace Testably.Abstractions.Tests.FileSystem.FileStream;

[FileSystemTests]
public class OptionsTests(FileSystemTestData testData) : FileSystemTestBase(testData)
{
	[Test]
	[AutoArguments]
	public async Task Options_DeleteOnClose_ShouldDeleteFileOnClose(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.Open,
			FileAccess.ReadWrite, FileShare.None, 10, FileOptions.DeleteOnClose);
		await That(FileSystem.File.Exists(path)).IsTrue();

		stream.Close();

		await That(FileSystem.File.Exists(path)).IsFalse();
	}

	[Test]
	[AutoArguments]
	public async Task Options_DeleteOnClose_ShouldDeleteFileOnDispose(
		string path, string contents)
	{
		FileSystem.File.WriteAllText(path, contents);

		using (FileSystemStream _ = FileSystem.FileStream.New(path, FileMode.Open,
			FileAccess.ReadWrite, FileShare.None, 10, FileOptions.DeleteOnClose))
		{
			// Delete on close
		}

		await That(FileSystem.File.Exists(path)).IsFalse();
	}

#if FEATURE_FILESYSTEM_LINK
	[Test]
	[AutoArguments]
	public async Task Options_DeleteOnClose_SymbolicLink_ShouldDeleteTargetOnWindowsAndLinkOnUnix(
		string path, string pathToTarget, string contents)
	{
		FileSystem.File.WriteAllText(pathToTarget, contents);
		FileSystem.File.CreateSymbolicLink(path, pathToTarget);

		FileSystem.FileStream.New(path, FileMode.Open,
			FileAccess.ReadWrite, FileShare.None, 10, FileOptions.DeleteOnClose).Dispose();

		if (Test.RunsOnWindows)
		{
			await That(FileSystem.File.Exists(pathToTarget)).IsFalse()
				.Because("Windows deletes the opened file, which is the target of the link");
			await That(FileSystem.File.Exists(path)).IsTrue();
		}
		else
		{
			await That(FileSystem.File.Exists(path)).IsFalse()
				.Because("Unix unlinks the opened path, which is the link");
			await That(FileSystem.File.ReadAllText(pathToTarget)).IsEqualTo(contents);
		}
	}
#endif

	[Test]
	[AutoArguments]
	[SupportedOSPlatform("windows")]
	public async Task Options_Encrypt_ShouldKeepEncryptionFlag(
		string path, string contents1, string contents2)
	{
		Skip.IfNot(Test.RunsOnWindows && FileSystem is MockFileSystem,
			"Encryption depends on the underlying device, if it is supported or not.");

		FileSystem.File.WriteAllText(path, contents1);
		FileSystem.File.Encrypt(path);
		byte[] bytes = Encoding.Default.GetBytes(contents2);

		using (FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.Open,
			FileAccess.ReadWrite, FileShare.None, 10, FileOptions.Encrypted))
		{
			stream.Write(bytes, 0, bytes.Length);
			stream.SetLength(bytes.Length);
		}

		await That(FileSystem.File.Exists(path)).IsTrue();
		await That(FileSystem.File.ReadAllText(path)).IsEqualTo(contents2);
		await That(FileSystem.File.GetAttributes(path)).HasFlag(FileAttributes.Encrypted);
	}

	[Test]
	[AutoArguments]
	public async Task Options_Encrypt_Unencrypted_ShouldBeIgnored(
		string path, string contents1, string contents2)
	{
		FileSystem.File.WriteAllText(path, contents1);
		byte[] bytes = Encoding.Default.GetBytes(contents2);

		using (FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.Open,
			FileAccess.ReadWrite, FileShare.None, 10, FileOptions.Encrypted))
		{
			stream.Write(bytes, 0, bytes.Length);
		}

		await That(FileSystem.File.GetAttributes(path)).DoesNotHaveFlag(FileAttributes.Encrypted);
		await That(FileSystem.File.ReadAllText(path)).IsEqualTo(contents2);
	}

	[Test]
	[AutoArguments]
	[SupportedOSPlatform("windows")]
	public async Task Options_EncryptedWithoutEncryptionOption_ShouldKeepEncryptionFlag(
		string path, string contents1, string contents2)
	{
		Skip.IfNot(Test.RunsOnWindows && FileSystem is MockFileSystem,
			"Encryption depends on the underlying device, if it is supported or not.");

		FileSystem.File.WriteAllText(path, contents1);
		FileSystem.File.Encrypt(path);
		byte[] bytes = Encoding.Default.GetBytes(contents2);

		using (FileSystemStream stream = FileSystem.FileStream.New(path, FileMode.Open,
			FileAccess.ReadWrite, FileShare.None, 10))
		{
			stream.Write(bytes, 0, bytes.Length);
			stream.SetLength(bytes.Length);
		}

		await That(FileSystem.File.Exists(path)).IsTrue();
		await That(FileSystem.File.ReadAllText(path)).IsEqualTo(contents2);
		await That(FileSystem.File.GetAttributes(path)).HasFlag(FileAttributes.Encrypted);
	}
}
