using System.IO;

namespace Testably.Abstractions.Tests.FileSystem.FileStream;

public class ConstructorTests
{
	[Test]
	public async Task Constructor_WithEmptyPath_ShouldThrowArgumentException()
	{
		void Act() => _ = new FileSystemStreamStub("");

		await That(Act).ThrowsExactly<ArgumentException>().WithParamName("path");
	}

	[Test]
	public async Task Constructor_WithNullPath_ShouldThrowArgumentNullException()
	{
		void Act() => _ = new FileSystemStreamStub(null!);

		await That(Act).ThrowsExactly<ArgumentNullException>().WithParamName("path");
	}

	private sealed class FileSystemStreamStub(string path)
		: FileSystemStream(new MemoryStream(), path, false);
}
