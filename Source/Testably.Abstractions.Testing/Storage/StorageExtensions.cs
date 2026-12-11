using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.Storage;

internal static class StorageExtensions
{
	public static AdjustedLocation AdjustLocationFromSearchPattern(
		this IStorage storage, MockFileSystem fileSystem, string path, string searchPattern)
	{
		if (searchPattern == null)
		{
			throw new ArgumentNullException(nameof(searchPattern));
		}

		if (fileSystem.Execute.IsNetFramework &&
		    searchPattern.EndsWith("..", StringComparison.Ordinal))
		{
			throw ExceptionFactory.SearchPatternCannotContainTwoDots();
		}

		IStorageLocation location = storage.GetLocation(path.EnsureValidFormat(fileSystem));
		string givenPath = path.StartsWith('\\', StringComparison.Ordinal) ? path : location.FriendlyName;
		if (searchPattern.StartsWith("..", StringComparison.Ordinal))
		{
			Stack<string> parentDirectories = new();
			StringBuilder givenPathPrefix = new();

			while (searchPattern.StartsWith(
				       ".." + fileSystem.Execute.Path.DirectorySeparatorChar,
				       StringComparison.Ordinal) ||
			       searchPattern.StartsWith(
				       ".." + fileSystem.Execute.Path.AltDirectorySeparatorChar,
				       StringComparison.Ordinal))
			{
				if (fileSystem.Execute.IsNetFramework)
				{
					throw ExceptionFactory.SearchPatternCannotContainTwoDots();
				}

				parentDirectories.Push(fileSystem.Execute.Path.GetFileName(location.FullPath));
				location = location.GetParent() ??
				           throw ExceptionFactory.AccessToPathDenied(location.FullPath);
				#pragma warning disable CA1846
				givenPathPrefix.Append(searchPattern, 0, 3);
				#pragma warning restore CA1846
				searchPattern = searchPattern.Substring(3);
			}

			if (parentDirectories.Any())
			{
				givenPathPrefix.Length--;
				givenPath = fileSystem.Execute.Path.Combine(
					givenPath,
					givenPathPrefix.ToString(),
					fileSystem.Execute.Path.Combine(parentDirectories.ToArray()));
			}
		}

		return new AdjustedLocation(location, searchPattern, givenPath);
	}

	/// <summary>
	///     Follows the symbolic links from the <paramref name="container" /> at the <paramref name="location" /> to the
	///     final target, as the real file system does when it opens a file, and updates the
	///     <paramref name="location" /> to the target.
	/// </summary>
	/// <returns>
	///     The container of the final target, or a <see cref="NullContainer" /> when the target is missing.
	/// </returns>
	public static IStorageContainer FollowSymbolicLinks(this IStorage storage,
		MockFileSystem fileSystem, IStorageContainer container, ref IStorageLocation location)
	{
		IStorageLocation link = location;
		for (int i = 0; container.LinkTarget != null; i++)
		{
			if (i == GetMaxSymbolicLinks(fileSystem.Execute))
			{
				throw TooManySymbolicLinks(fileSystem.Execute, link.FullPath);
			}

			// A relative target is resolved from the directory the link is stored in, not from the given path.
			IStorageLocation storedLink = storage.ResolveDirectoryLinks(location) ?? location;
			string linkDirectory = storedLink.GetParent()?.FullPath ?? storedLink.FullPath;
			location = storage.GetLocation(
				fileSystem.Execute.Path.Combine(linkDirectory, container.LinkTarget));
			container = storage.GetContainer(location);
		}

		return container;
	}

	/// <summary>
	///     Opening the <paramref name="link" /> fails when the directory of its missing <paramref name="target" /> is a
	///     file. When the directory is missing, Windows fails as well, while Unix only checks the directory of the
	///     link and reports the file as missing.
	/// </summary>
	public static void ThrowIfLinkTargetDirectoryIsInvalid(this IStorage storage,
		MockFileSystem fileSystem, IStorageLocation link, IStorageLocation target)
	{
		IStorageContainer? directory = storage.GetContainer(target.GetParent());
		if (directory?.Type == FileSystemTypes.File ||
		    (directory is NullContainer && fileSystem.Execute.IsWindows))
		{
			throw ExceptionFactory.DirectoryNotFound(link.FullPath);
		}

		if (directory is NullContainer)
		{
			throw ExceptionFactory.FileNotFound(link.FullPath);
		}
	}

	/// <summary>
	///     The kernel limits of symbolic links followed when a path is opened: 63 reparse points on Windows,
	///     <c>MAXSYMLINKS</c> on Linux (40) and macOS (32).
	/// </summary>
	internal static int GetMaxSymbolicLinks(Execute execute)
	{
		if (execute.IsWindows)
		{
			return 63;
		}

		return execute.IsMac ? 32 : 40;
	}

	/// <summary>
	///     Beyond the <see cref="GetMaxSymbolicLinks" />, Windows fails with <c>ERROR_CANT_RESOLVE_FILENAME</c> and Unix
	///     with <c>ELOOP</c>.
	/// </summary>
	internal static IOException TooManySymbolicLinks(Execute execute, string path)
	{
		if (execute.IsWindows)
		{
			return ExceptionFactory.FileNameCannotBeResolved(path);
		}

		return ExceptionFactory.TooManyLevelsOfSymbolicLinks(path, execute.IsMac ? 62 : 40);
	}

	internal sealed class AdjustedLocation
	{
		public string GivenPath { get; }

		public IStorageLocation Location { get; }
		public string SearchPattern { get; }

		public AdjustedLocation(IStorageLocation location, string searchPattern,
			string givenPath)
		{
			Location = location;
			SearchPattern = searchPattern;
			GivenPath = givenPath;
		}
	}
}
