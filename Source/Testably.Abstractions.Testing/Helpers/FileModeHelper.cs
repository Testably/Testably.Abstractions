using System.IO;
using Testably.Abstractions.Helpers;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.Helpers;

internal static class FileModeHelper
{
	/// <summary>
	///     Returns the file container to open at <paramref name="location" /> in <paramref name="mode" />, creating it
	///     when the mode allows, and throws what the real file system throws when it cannot be opened. The
	///     <paramref name="fileLocation" /> of the opened file is the final target when <paramref name="location" />
	///     is a symbolic link.
	/// </summary>
	internal static IStorageContainer GetFileContainer(MockFileSystem fileSystem,
		IStorageLocation location,
		FileMode mode,
		FileAccess access,
		out IStorageLocation fileLocation,
		IFileSystemExtensibility? extensibility = null)
	{
		location.ThrowExceptionIfNotFound(fileSystem, true);
		IStorageContainer container = fileSystem.Storage.GetContainer(location);
		fileLocation = location;
		// On Unix, `CreateNew` fails on an existing link without following it, even when its target is missing,
		// while Windows follows the link and creates the missing target.
		if ((mode != FileMode.CreateNew || fileSystem.Execute.IsWindows) && container.LinkTarget != null)
		{
			container = fileSystem.Storage.FollowSymbolicLinks(fileSystem, container, ref fileLocation);
		}

		if (container is NullContainer)
		{
			if (!ReferenceEquals(fileLocation, location))
			{
				fileSystem.Storage.ThrowIfLinkTargetDirectoryIsInvalid(fileSystem, location, fileLocation);
			}

			if (mode is FileMode.Open or FileMode.Truncate)
			{
				throw ExceptionFactory.FileNotFound(location.FullPath);
			}

			container = fileSystem.Storage.GetOrCreateContainer(fileLocation,
				InMemoryContainer.NewFile,
				extensibility);
		}
		else if (container.Type == FileSystemTypes.Directory)
		{
			if (fileSystem.Execute.IsWindows)
			{
				throw ExceptionFactory.AccessToPathDenied(location.FullPath);
			}

			throw ExceptionFactory.FileAlreadyExists(location.FullPath, 17);
		}
		else if (mode == FileMode.CreateNew)
		{
			throw ExceptionFactory.FileAlreadyExists(location.FullPath,
				fileSystem.Execute.IsWindows ? -2147024816 : 17);
		}

		if (container.Attributes.HasFlag(FileAttributes.ReadOnly) &&
		    access.HasFlag(FileAccess.Write))
		{
			throw ExceptionFactory.AccessToPathDenied(location.FullPath);
		}

		return container;
	}

	internal static void ThrowIfInvalidModeAccess(FileMode mode, FileAccess access)
	{
		if (mode == FileMode.Append)
		{
			if (access == FileAccess.Read)
			{
				throw ExceptionFactory.InvalidAccessCombination(mode, access);
			}

			if (access != FileAccess.Write)
			{
				throw ExceptionFactory.AppendAccessOnlyInWriteOnlyMode();
			}
		}

		if (!access.HasFlag(FileAccess.Write) &&
		    (mode == FileMode.Truncate || mode == FileMode.CreateNew ||
		     mode == FileMode.Create || mode == FileMode.Append))
		{
			throw ExceptionFactory.InvalidAccessCombination(mode, access);
		}
	}
}
