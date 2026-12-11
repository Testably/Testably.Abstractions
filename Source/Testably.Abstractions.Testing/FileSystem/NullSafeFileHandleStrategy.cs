using Microsoft.Win32.SafeHandles;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Null object of a <see cref="SafeFileHandleStrategy" /> which throws an exception.
/// </summary>
public class NullSafeFileHandleStrategy : SafeFileHandleStrategy
{
	/// <inheritdoc cref="SafeFileHandleStrategy.MapSafeFileHandle(SafeFileHandle)" />
	public override SafeFileHandleMock MapSafeFileHandle(SafeFileHandle fileHandle)
	{
		if (fileHandle.IsInvalid)
		{
			throw ExceptionFactory.HandleIsInvalid();
		}

		throw ExceptionFactory.NotSupportedSafeFileHandle();
	}
}
