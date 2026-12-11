using System;
using System.Diagnostics.CodeAnalysis;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.Storage;

internal static class LocationExtensions
{
	public static IStorageLocation ThrowExceptionIfNotFound(
		this IStorageLocation location,
		MockFileSystem fileSystem,
		bool allowMissingFile = false,
		Func<string, Exception>? onDirectoryNotFound = null,
		Func<string, Exception>? onFileNotFound = null)
	{
		if (fileSystem.Storage.GetContainer(location) is NullContainer)
		{
			ThrowIfTooManySymbolicLinks(fileSystem, location);
			IStorageLocation? parentLocation = location.GetParent();
			if (parentLocation != null &&
			    !string.Equals(
				    fileSystem.Execute.Path.GetPathRoot(parentLocation.FullPath),
				    parentLocation.FullPath,
				    fileSystem.Execute.StringComparisonMode) &&
			    IsMissingDirectory(fileSystem, parentLocation))
			{
				throw onDirectoryNotFound?.Invoke(location.FullPath)
				      ?? ExceptionFactory.DirectoryNotFound(location.FullPath);
			}

			if (!allowMissingFile)
			{
				throw onFileNotFound?.Invoke(location.FullPath)
				      ?? ExceptionFactory.FileNotFound(location.FullPath);
			}
		}

		return location;
	}

	[return: NotNullIfNotNull("location")]
	public static IStorageLocation? ThrowIfNotFound(
		this IStorageLocation? location,
		MockFileSystem fileSystem,
		Action fileNotFoundException,
		Action? directoryNotFoundException = null)
	{
		if (location == null)
		{
			fileNotFoundException();
		}

		if (fileSystem.Storage.GetContainer(location) is NullContainer)
		{
			ThrowIfTooManySymbolicLinks(fileSystem, location!);
			IStorageLocation? parentLocation = location?.GetParent();
			if (directoryNotFoundException != null &&
			    parentLocation != null &&
			    !string.Equals(
				    fileSystem.Execute.Path.GetPathRoot(parentLocation.FullPath),
				    parentLocation.FullPath,
				    fileSystem.Execute.StringComparisonMode) &&
			    IsMissingDirectory(fileSystem, parentLocation))
			{
				directoryNotFoundException.Invoke();
			}
			else
			{
				fileNotFoundException();
			}
		}

		return location;
	}

	/// <summary>
	///     A directory is looked up through its symbolic links, so a link to a missing target is a missing directory.
	/// </summary>
	private static bool IsMissingDirectory(MockFileSystem fileSystem, IStorageLocation location)
	{
		IStorageContainer container = fileSystem.Storage.GetContainer(location);
		if (container.LinkTarget != null)
		{
			container = fileSystem.Storage.FollowSymbolicLinks(fileSystem, container, ref location);
		}

		return container is NullContainer;
	}

	/// <summary>
	///     Too many symbolic links in the directories of the <paramref name="location" /> fail the lookup instead of
	///     reporting it as missing.
	/// </summary>
	private static void ThrowIfTooManySymbolicLinks(MockFileSystem fileSystem, IStorageLocation location)
	{
		if (fileSystem.Storage.ResolveDirectoryLinks(location) == null)
		{
			throw StorageExtensions.TooManySymbolicLinks(fileSystem.Execute, location.FullPath);
		}
	}
}
