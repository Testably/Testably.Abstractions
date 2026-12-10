using Microsoft.Win32.SafeHandles;
using Testably.Abstractions.Testing.FileSystem;

namespace Testably.Abstractions.Testing.Tests.FileSystem;

public class NullSafeFileHandleStrategyTests
{
	[Test]
	public async Task MapSafeFileHandle_InvalidHandle_ShouldThrowArgumentException()
	{
		using SafeFileHandle fileHandle = new(new IntPtr(-1), false);
		NullSafeFileHandleStrategy sut = new();

		void Act()
		{
			sut.MapSafeFileHandle(fileHandle);
		}

		await That(Act).ThrowsExactly<ArgumentException>().WithParamName("handle");
	}

	[Test]
	public async Task MapSafeFileHandle_ValidHandle_ShouldThrowNotSupportedException()
	{
		using SafeFileHandle fileHandle = new(new IntPtr(1), false);
		NullSafeFileHandleStrategy sut = new();

		void Act()
		{
			sut.MapSafeFileHandle(fileHandle);
		}

		await That(Act).ThrowsExactly<NotSupportedException>()
			.WithMessage("*WithSafeFileHandleStrategy*").AsWildcard();
	}
}
