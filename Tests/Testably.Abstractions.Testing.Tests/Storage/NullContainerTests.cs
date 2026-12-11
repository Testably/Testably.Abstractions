using System.IO;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.Tests.Storage;

public class NullContainerTests
{
	[Test]
	[AutoArguments]
	public async Task AppendBytes_ShouldReturnEmptyArray(byte[] bytes)
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		sut.AppendBytes(bytes);

		await That(sut.GetBytes()).IsEmpty();
	}

	[Test]
	public async Task Unlink_ShouldReturnEmptyArray()
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		sut.Unlink();

		await That(sut.GetBytes()).IsEmpty();
	}

	[Test]
	public async Task Constructor_ShouldSetFileAndTimeSystem()
	{
		MockFileSystem fileSystem = new();

		IStorageContainer sut = NullContainer.New(fileSystem);

		await That(sut.FileSystem).IsSameAs(fileSystem);
		await That(sut.TimeSystem).IsSameAs(fileSystem.TimeSystem);
	}

	[Test]
	public async Task CreationTime_WithUnspecifiedKind_ShouldReturnNullTime()
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		DateTime result = sut.CreationTime.Get(DateTimeKind.Unspecified);

		await That(result).IsEqualTo(new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc));
	}

	[Test]
	public async Task Decrypt_ShouldReturnEmptyArray()
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		sut.Decrypt();

		await That(sut.GetBytes()).IsEmpty();
	}

	[Test]
	public async Task Encrypt_ShouldReturnEmptyArray()
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		sut.Encrypt();

		await That(sut.GetBytes()).IsEmpty();
	}

	[Test]
	public async Task GetBytes_ShouldReturnEmptyArray()
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		await That(sut.GetBytes()).IsEmpty();
	}

	[Test]
	[AutoArguments]
	public async Task LinkTarget_ShouldAlwaysReturnNull(string linkTarget)
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);
		await That(sut.LinkTarget).IsNull();

		sut.LinkTarget = linkTarget;

		await That(sut.LinkTarget).IsNull();
	}

	[Test]
	[AutoArguments]
	public async Task RequestAccess_Dispose_Twice_ShouldDoNothing(FileAccess access,
		FileShare share)
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		IStorageAccessHandle result = sut.RequestAccess(access, share);
		result.Dispose();

		Exception? exception = Record.Exception(() =>
		{
			result.Dispose();
		});

		await That(exception).IsNull();
	}

	[Test]
	[AutoArguments]
	public async Task RequestAccess_ShouldReturnNullObject(FileAccess access, FileShare share,
		bool deleteAccess)
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		IStorageAccessHandle result = sut.RequestAccess(access, share, deleteAccess);

		await That(result.Access).IsEqualTo(access);
		await That(result.Share).IsEqualTo(share);
		await That(result.DeleteAccess).IsEqualTo(deleteAccess);
	}

	[Test]
	public async Task Type_ShouldBeDirectoryOrFile()
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		await That(sut.Type).IsEqualTo(FileSystemTypes.DirectoryOrFile);
	}

	[Test]
	[AutoArguments]
	public async Task UpdateLocation_ShouldReturnSameInstance(string path)
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);
		IStorageLocation location = fileSystem.Storage.GetLocation(path);

		IStorageContainer result = sut.UpdateLocation(location);

		await That(result).IsSameAs(sut);
	}

	[Test]
	[AutoArguments]
	public async Task WriteBytes_ShouldReturnEmptyArray(byte[] bytes)
	{
		MockFileSystem fileSystem = new();
		IStorageContainer sut = NullContainer.New(fileSystem);

		sut.WriteBytes(bytes);

		await That(sut.GetBytes()).IsEmpty();
	}
}
