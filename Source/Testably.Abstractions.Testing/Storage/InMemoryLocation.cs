using System;
using Testably.Abstractions.Testing.FileSystem;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.Storage;

internal sealed class InMemoryLocation : IStorageLocation
{
	private readonly MockFileSystem _fileSystem;

	private readonly int _hashCode;

	private readonly string _key;

	/// <summary>
	///     Marks a location without parent in <see cref="_parent" />.
	/// </summary>
	private static readonly object NoParent = new();

	/// <summary>
	///     The parent is requested several times per created file, so it is resolved only once. A single field keeps
	///     the cache consistent without a lock.
	/// </summary>
	private object? _parent;

	private InMemoryLocation(
		MockFileSystem fileSystem,
		IStorageDrive? drive,
		string fullPath,
		string friendlyName)
	{
		_fileSystem = fileSystem;
		FullPath = fullPath
			.NormalizePath(_fileSystem)
			.TrimOnWindows(_fileSystem);
		_key = NormalizeKey(_fileSystem, FullPath);
		// A location is looked up in the storage several times, so the hash code is computed only once.
#if NETSTANDARD2_0
		#pragma warning disable MA0021 // Use StringComparer.GetHashCode
		_hashCode = _key.ToLowerInvariant().GetHashCode();
		#pragma warning restore MA0021 // Use StringComparer.GetHashCode
#else
		_hashCode = _key.GetHashCode(_fileSystem.Execute.StringComparisonMode);
#endif
		if (_fileSystem.Execute.IsNetFramework)
		{
			friendlyName = friendlyName.TrimOnWindows(_fileSystem);
		}

		// The public name would register an access in the statistics of the file system.
		string? driveName = drive is DriveInfoMock driveInfo ? driveInfo.GetName() : drive?.Name;
		IsRooted = string.Equals(driveName, fullPath,
			           StringComparison.OrdinalIgnoreCase) ||
		           (driveName?.Length == fullPath.Length + 1 &&
		            string.Compare(driveName, 1, fullPath, 0, fullPath.Length,
			            StringComparison.OrdinalIgnoreCase) == 0);
		FriendlyName = friendlyName;
		Drive = drive;
	}

	#region IStorageLocation Members

	/// <inheritdoc cref="IStorageLocation.Drive" />
	public IStorageDrive? Drive { get; }

	/// <inheritdoc cref="IStorageLocation.FriendlyName" />
	public string FriendlyName { get; }

	/// <inheritdoc cref="IStorageLocation.FullPath" />
	public string FullPath { get; }

	/// <inheritdoc cref="IStorageLocation.IsRooted" />
	public bool IsRooted { get; }

	/// <inheritdoc cref="IEquatable{IStorageLocation}.Equals(IStorageLocation)" />
	public bool Equals(IStorageLocation? other)
	{
		if (ReferenceEquals(null, other))
		{
			return false;
		}

		if (ReferenceEquals(this, other))
		{
			return true;
		}

		if (other is InMemoryLocation location)
		{
			return _key.Equals(location._key, _fileSystem.Execute.StringComparisonMode);
		}

		return NormalizeKey(_fileSystem, FullPath)
			.Equals(NormalizeKey(_fileSystem, other.FullPath),
				_fileSystem.Execute.StringComparisonMode);
	}

	/// <inheritdoc cref="object.Equals(object?)" />
	public override bool Equals(object? obj)
		=> ReferenceEquals(this, obj) ||
		   (obj is IStorageLocation other && Equals(other));

	/// <inheritdoc cref="object.GetHashCode()" />
	public override int GetHashCode()
		=> _hashCode;

	/// <inheritdoc cref="IStorageLocation.GetParent()" />
	public IStorageLocation? GetParent()
	{
		_parent ??= (object?)ResolveParent() ?? NoParent;
		return _parent as IStorageLocation;
	}

	private IStorageLocation? ResolveParent()
	{
		string fullPathWithoutTrailingSeparator = FullPath
			.TrimEnd(_fileSystem.Path.DirectorySeparatorChar);
		string? parentPath =
			_fileSystem.Execute.Path.GetDirectoryName(fullPathWithoutTrailingSeparator);
		if (string.Equals(
			    _fileSystem.Execute.Path.GetPathRoot(fullPathWithoutTrailingSeparator),
			    FullPath,
			    _fileSystem.Execute.StringComparisonMode)
		    || parentPath == null)
		{
			return null;
		}

		return New(
			_fileSystem,
			Drive,
			parentPath,
			GetFriendlyNameParent(parentPath));
	}

	private string GetFriendlyNameParent(string parentPath)
	{
		if (_fileSystem.Execute.IsNetFramework)
		{
			return _fileSystem.Execute.Path.GetFileName(parentPath);
		}

		return parentPath;
	}

	#endregion

	/// <summary>
	///     Creates a new <see cref="IStorageLocation" /> on the specified <paramref name="drive" /> with the given
	///     <paramref name="path" />
	/// </summary>
	/// <param name="fileSystem">The file system.</param>
	/// <param name="drive">The drive on which the path is located.</param>
	/// <param name="path">The full path on the <paramref name="drive" />.</param>
	/// <param name="friendlyName">The friendly name is the provided name or the full path.</param>
	internal static IStorageLocation New(
		MockFileSystem fileSystem,
		IStorageDrive? drive,
		string path,
		string? friendlyName = null)
	{
		if (path == string.Empty)
		{
			throw ExceptionFactory.PathIsEmpty(nameof(path));
		}

		friendlyName ??= path;
		return new InMemoryLocation(fileSystem, drive, path, friendlyName);
	}

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> FullPath;

	private static string NormalizeKey(MockFileSystem fileSystem, string fullPath)
	{
		fullPath = fullPath.RemoveNtDeviceAliasPrefix(fileSystem.Execute);
#if FEATURE_PATH_ADVANCED
		return fileSystem.Execute.Path.TrimEndingDirectorySeparator(fullPath);
#else
		return FileFeatureExtensionMethods.TrimEndingDirectorySeparator(
			fileSystem,
			fullPath,
			fileSystem.Execute.Path.DirectorySeparatorChar,
			fileSystem.Execute.Path.AltDirectorySeparatorChar);
#endif
	}
}
