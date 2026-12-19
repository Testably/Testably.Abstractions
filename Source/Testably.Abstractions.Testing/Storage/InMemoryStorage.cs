using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using Testably.Abstractions.Helpers;
using Testably.Abstractions.Testing.FileSystem;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.Storage;

/// <summary>
///     The container storing the current data of the <see cref="IFileSystem" /> in memory.
/// </summary>
internal sealed class InMemoryStorage : IStorage
{
	private readonly ContainerDictionary _containers = new();

	/// <summary>
	///     The first open file handle (linked via <see cref="FileHandle.Next" />), keyed by the file instead of its path,
	///     so that all hard links to a file share them.
	/// </summary>
	private readonly Dictionary<object, FileHandle> _fileHandles = new();

	/// <summary>
	///     Guards all access to <see cref="_fileHandles" />, so that checking and registering a handle is atomic.
	/// </summary>
#if NET9_0_OR_GREATER
	private readonly Lock _fileHandlesLock = new();
#else
	private readonly object _fileHandlesLock = new();
#endif

	/// <summary>
	///     Created once, so that a file handle needs no closure to release its access.
	/// </summary>
	private readonly Action<FileHandle> _releaseAccess;

	private readonly List<(GlobPattern, bool, FileVersionInfoContainer)>
		_fileVersions = new();

	/// <summary>
	///     A mock rarely has more than one drive, so a single lock suffices instead of one per processor.
	/// </summary>
	private readonly ConcurrentDictionary<string, IStorageDrive> _drives =
		new(1, 1, StringComparer.OrdinalIgnoreCase);

	private readonly MockFileSystem _fileSystem;

	public InMemoryStorage(MockFileSystem fileSystem)
	{
		_fileSystem = fileSystem;
		_releaseAccess = ReleaseAccess;
		CurrentDirectory = string.Empty.PrefixRoot(_fileSystem);
		DriveInfoMock mainDrive = DriveInfoMock.New(CurrentDirectory, _fileSystem);
		_drives.TryAdd(mainDrive.GetName(), mainDrive);
		IStorageLocation rootLocation =
			InMemoryLocation.New(_fileSystem, mainDrive, mainDrive.GetName());
		_containers.TryAdd(rootLocation, InMemoryContainer.NewDirectory(rootLocation, _fileSystem));

		MainDrive = mainDrive;
	}

	#region IStorage Members

	/// <inheritdoc cref="IStorage.CurrentDirectory" />
	public string CurrentDirectory { get; set; }

	/// <inheritdoc cref="IStorage.MainDrive" />
	public IStorageDrive MainDrive { get; }

	/// <inheritdoc cref="IStorage.Copy(IStorageLocation, IStorageLocation, bool)" />
	public IStorageLocation? Copy(IStorageLocation source,
		IStorageLocation destination,
		bool overwrite = false)
	{
		IStorageLocation givenDestination = destination;
		destination = ResolveDirectoryLinksOrThrow(destination);
		ThrowIfParentDoesNotExist(destination, _ => ExceptionFactory.DirectoryNotFound());
		if (IsParentFile(destination))
		{
			throw ExceptionFactory.DirectoryNotFound(givenDestination.FullPath);
		}

		if (!TryGetCopySource(source, out IStorageContainer? sourceContainer))
		{
			return null;
		}

		if (sourceContainer.Type != FileSystemTypes.File)
		{
			throw ExceptionFactory.AccessToPathDenied(source.FullPath);
		}

		using (_ = sourceContainer.RequestAccess(FileAccess.Read, FileShare.ReadWrite))
		{
			if (TryGetCopyDestination(sourceContainer, destination, overwrite,
				out IStorageContainer? copiedContainer))
			{
				copiedContainer.WriteBytes(sourceContainer.GetBytes().ToArray());
				if (_fileSystem.Execute.IsMac)
				{
					copiedContainer.LastAccessTime.Set(
						sourceContainer.LastAccessTime.Get(DateTimeKind.Local),
						DateTimeKind.Local);
				}

#if NET8_0_OR_GREATER
				if (_fileSystem.Execute.IsLinux)
#else
				if (!_fileSystem.Execute.IsWindows)
#endif
				{
					sourceContainer.AdjustTimes(TimeAdjustments.LastAccessTime);
				}

				copiedContainer.Attributes = sourceContainer.Attributes;
				if (_fileSystem.Execute.IsWindows)
				{
					if (sourceContainer.Type == FileSystemTypes.File)
					{
						copiedContainer.Attributes |= FileAttributes.Archive;
					}
				}
				else
				{
					copiedContainer.CreationTime.Set(
						sourceContainer.CreationTime.Get(DateTimeKind.Local),
						DateTimeKind.Local);
				}

				copiedContainer.LastWriteTime.Set(
					sourceContainer.LastWriteTime.Get(DateTimeKind.Local),
					DateTimeKind.Local);
				return givenDestination;
			}

			throw ExceptionFactory.CannotCreateFileWhenAlreadyExists(_fileSystem.Execute.IsWindows
				? -2147024816
				: 17);
		}
	}

#if FEATURE_FILESYSTEM_HARDLINK
	/// <inheritdoc cref="IStorage.CreateHardLink(IStorageLocation, IStorageLocation)" />
	public IStorageContainer CreateHardLink(IStorageLocation location, IStorageLocation target)
	{
		location = ResolveDirectoryLinksOrThrow(location);
		target = ResolveDirectoryLinksOrThrow(target);
		IStorageLocation? parentLocation = location.GetParent();
		if (parentLocation is { IsRooted: false } &&
		    !_containers.ContainsKey(parentLocation))
		{
			throw ExceptionFactory.DirectoryNotFound(location.FriendlyName);
		}

		if (!_containers.TryGetValue(target, out IStorageContainer? targetContainer))
		{
			IStorageLocation? targetParent = target.GetParent();
			bool isDirectoryNotFound = _fileSystem.Execute.IsWindows
				? targetParent is { IsRooted: false } && !_containers.ContainsKey(targetParent)
				// Unix only checks the parent of the link path exactly as it was passed, which is missing for a bare file name.
				: string.IsNullOrEmpty(_fileSystem.Execute.Path.GetDirectoryName(location.FriendlyName));
			if (isDirectoryNotFound)
			{
				throw ExceptionFactory.DirectoryNotFound(location.FriendlyName);
			}

			throw ExceptionFactory.FileNotFound(location.FriendlyName);
		}

		// Linux creates the new name before it checks the type of the target, Windows and macOS do it the other way round.
		if (_fileSystem.Execute.IsLinux && _containers.ContainsKey(location))
		{
			throw CannotCreateHardLinkAsAlreadyExists(location);
		}

		if (targetContainer is not InMemoryContainer { Type: FileSystemTypes.File } file)
		{
			throw ExceptionFactory.AccessDenied(location.FriendlyName);
		}

		if (_containers.ContainsKey(location))
		{
			throw CannotCreateHardLinkAsAlreadyExists(location);
		}

		if (location.Drive != target.Drive)
		{
			throw ExceptionFactory.NotSameDevice(location.FriendlyName);
		}

		ChangeDescription fileSystemChange =
			_fileSystem.ChangeHandler.NotifyPendingChange(
				WatcherChangeTypes.Created,
				FileSystemTypes.File,
				ToNotifyFilters(FileSystemTypes.File),
				location);
		InMemoryContainer link = file.CreateLink(location);
		if (!link.TryRegisterLink())
		{
			throw ExceptionFactory.FileNotFound(location.FriendlyName);
		}

		if (!_containers.TryAdd(location, link))
		{
			link.Unlink();
			throw CannotCreateHardLinkAsAlreadyExists(location);
		}

		CheckAndAdjustParentDirectoryTimes(location);
		_fileSystem.ChangeHandler.NotifyCompletedChange(fileSystemChange);
		return link;
	}

	private IOException CannotCreateHardLinkAsAlreadyExists(IStorageLocation location)
		=> _fileSystem.Execute.IsWindows
			? ExceptionFactory.CannotCreateFileAsAlreadyExists(_fileSystem.Execute,
				location.FriendlyName)
			: ExceptionFactory.FileAlreadyExists(location.FriendlyName, 17);
#endif

	/// <inheritdoc cref="IStorage.DeleteContainer(IStorageLocation, FileSystemTypes, bool)" />
	public bool DeleteContainer(
		IStorageLocation location,
		FileSystemTypes expectedType,
		bool recursive = false)
	{
		IStorageLocation givenLocation = location;
		location = ResolveDirectoryLinksOrThrow(location);
		if (!_containers.TryGetValue(location, out IStorageContainer? container))
		{
			IStorageLocation? parentLocation = location.GetParent();
			if (parentLocation != null && !_containers.ContainsKey(parentLocation))
			{
				throw ExceptionFactory.DirectoryNotFound(
					givenLocation.GetParent()?.FullPath ?? parentLocation.FullPath);
			}

			return false;
		}

		ValidateContainerType(container.Type, expectedType, _fileSystem.Execute, givenLocation);
		
		ValidateDeleteHandle(container, location.FullPath);
		
		// Deleting a directory link removes only the link, also when deleting recursively.
		if (container is { Type: FileSystemTypes.Directory, LinkTarget: null })
		{
			IEnumerable<IStorageLocation> children =
				EnumerateLocations(location, FileSystemTypes.DirectoryOrFile, false);
			if (recursive)
			{
				foreach (IStorageLocation key in children)
				{
					DeleteContainer(key, FileSystemTypes.DirectoryOrFile, recursive: true);
				}
			}
			else if (children.Any())
			{
				throw ExceptionFactory.DirectoryNotEmpty(_fileSystem.Execute, givenLocation.FullPath);
			}
		}

		ChangeDescription fileSystemChange =
			_fileSystem.ChangeHandler.NotifyPendingChange(
				WatcherChangeTypes.Deleted,
				container.Type,
				ToNotifyFilters(container.Type),
				location);

		using (container.RequestAccess(FileAccess.Write, FileShare.ReadWrite,
			ignoreMetadataErrors: false,
			deleteAccess: true))
		{
			if (_containers.TryRemove(location, out IStorageContainer? removed))
			{
				removed.Unlink();
				_fileSystem.ChangeHandler.NotifyCompletedChange(fileSystemChange);
				CheckAndAdjustParentDirectoryTimes(location);
				return true;
			}
		}

		return false;
	}

	/// <inheritdoc cref="IStorage.EnumerateLocations(IStorageLocation, FileSystemTypes, bool, string, EnumerationOptions?)" />
	public IEnumerable<IStorageLocation> EnumerateLocations(
		IStorageLocation location,
		FileSystemTypes type,
		bool requestParentAccess,
		string searchPattern = EnumerationOptionsHelper.DefaultSearchPattern,
		EnumerationOptions? enumerationOptions = null)
	{
		ValidateExpression(searchPattern);
#if FEATURE_FILESYSTEM_RANDOMACCESS
		_fileSystem.SafeFileHandleRegistry.ReleaseClosedHandles();
#endif
		IStorageLocation directory = location;
		if (_fileSystem.HasSymbolicLinks)
		{
			int remainingLinks = StorageExtensions.GetMaxSymbolicLinks(_fileSystem.Execute);
			directory = ResolveLinks(location, ref remainingLinks) ??
			            throw StorageExtensions.TooManySymbolicLinks(_fileSystem.Execute, location.FullPath);
		}

		if (!_containers.TryGetValue(directory, out IStorageContainer? parentContainer))
		{
			throw ExceptionFactory.DirectoryNotFound(location.FullPath);
		}

		IDisposable parentAccess = new NoOpDisposable();
		if (requestParentAccess)
		{
			parentAccess = parentContainer.RequestAccess(FileAccess.Read, FileShare.ReadWrite);
		}

		return EnumerateLocationsImpl(location, directory, type, searchPattern,
			enumerationOptions, parentAccess);
	}

	/// <summary>
	///     Internal implementation of location enumeration that uses yield return.
	///     This method contains the actual enumeration logic and is only called after validation passes.
	///     The entries of the resolved <paramref name="directory" /> are returned below the given
	///     <paramref name="location" />, as the real file system builds them from the given path.
	/// </summary>
	private IEnumerable<IStorageLocation> EnumerateLocationsImpl(
		IStorageLocation location,
		IStorageLocation directory,
		FileSystemTypes type,
		string searchPattern,
		EnumerationOptions? enumerationOptions,
		IDisposable parentAccess)
	{
		using (parentAccess)
		{
			enumerationOptions ??= EnumerationOptionsHelper.Compatible;

			string fullPath = directory.FullPath;

			if (enumerationOptions.MatchType == MatchType.Win32)
			{
				EnumerationOptionsHelper.NormalizeInputs(_fileSystem.Execute,
					ref fullPath,
					ref searchPattern);
			}

			string fullPathWithoutTrailingSlash = fullPath;
			if (!fullPath.EndsWith(_fileSystem.Execute.Path.DirectorySeparatorChar,
				StringComparison.Ordinal))
			{
				fullPath += _fileSystem.Execute.Path.DirectorySeparatorChar;
			}
			else if (!string.Equals(_fileSystem.Execute.Path.GetPathRoot(fullPath), fullPath,
				_fileSystem.Execute.StringComparisonMode))
			{
				fullPathWithoutTrailingSlash =
					fullPathWithoutTrailingSlash.TrimEnd(
						_fileSystem.Execute.Path.DirectorySeparatorChar);
			}

			if (enumerationOptions.ReturnSpecialDirectories &&
			    type == FileSystemTypes.Directory)
			{
				string specialDirectoriesPath = ReferenceEquals(location, directory)
					? fullPath
					: location.FullPath.TrimEnd(_fileSystem.Execute.Path.DirectorySeparatorChar) +
					  _fileSystem.Execute.Path.DirectorySeparatorChar;
				foreach (IStorageLocation specialDirectory in EnumerateSpecialDirectories(location,
					specialDirectoriesPath))
				{
					yield return specialDirectory;
				}
			}

			string preparedSearchPattern = EnumerationOptionsHelper.PrepareSearchPattern(
				_fileSystem.Execute, enumerationOptions, searchPattern);
			Dictionary<string, bool> accessibleAncestors = new(
				_fileSystem.Execute.StringComparisonMode == StringComparison.Ordinal
					? StringComparer.Ordinal
					: StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<IStorageLocation, IStorageContainer> item in _containers
				.Where(x => x.Key.FullPath.StartsWith(fullPath,
					            _fileSystem.Execute.StringComparisonMode) &&
				            !x.Key.Equals(directory))
				.OrderBy(x => x.Key.FullPath))
			{
				// Directories must be checked even when only files are enumerated, as they are recursed into.
				if (IncludeItemInEnumeration(item, fullPathWithoutTrailingSlash,
					    enumerationOptions, accessibleAncestors) &&
				    (type & item.Value.Type) == item.Value.Type &&
				    MatchesSearchPattern(item.Key.FullPath, enumerationOptions,
					    preparedSearchPattern, searchPattern))
				{
					yield return GetEnumeratedLocation(location, directory, item.Key);
				}
			}
		}
	}

	/// <summary>
	///     An <paramref name="entry" /> of the resolved <paramref name="directory" /> is returned below the given
	///     <paramref name="location" />.
	/// </summary>
	private IStorageLocation GetEnumeratedLocation(IStorageLocation location, IStorageLocation directory,
		IStorageLocation entry)
		=> ReferenceEquals(location, directory)
			? entry
			: GetLocation(_fileSystem.Execute.Path.Combine(location.FullPath,
				entry.FullPath.Substring(directory.FullPath.Length)
					.TrimStart(_fileSystem.Execute.Path.DirectorySeparatorChar)));

	private IEnumerable<IStorageLocation> EnumerateSpecialDirectories(
		IStorageLocation location,
		string fullPath)
	{
		IStorageDrive? drive = _fileSystem.Storage.GetDrive(fullPath);
		if (drive == null &&
		    !fullPath.IsUncPath(_fileSystem))
		{
			drive = _fileSystem.Storage.MainDrive;
		}

		string prefix =
			location.FriendlyName.EndsWith(_fileSystem.Execute.Path.DirectorySeparatorChar,
			StringComparison.Ordinal)
				? location.FriendlyName
				: location.FriendlyName + _fileSystem.Execute.Path.DirectorySeparatorChar;

		yield return InMemoryLocation.New(_fileSystem, drive, fullPath,
			$"{prefix}.");
		string? parentPath = _fileSystem.Execute.Path.GetDirectoryName(
			fullPath.TrimEnd(_fileSystem.Execute.Path
				.DirectorySeparatorChar));
		if (parentPath != null || !_fileSystem.Execute.IsWindows)
		{
			yield return InMemoryLocation.New(_fileSystem, drive, parentPath ?? "/",
				$"{prefix}..");
		}
	}

	private bool MatchesSearchPattern(string itemPath,
		EnumerationOptions enumerationOptions,
		string preparedSearchPattern,
		string searchPattern)
	{
		if (itemPath.EndsWith(_fileSystem.Execute.Path.DirectorySeparatorChar,
			StringComparison.Ordinal))
		{
			itemPath = itemPath.TrimEnd(_fileSystem.Execute.Path.DirectorySeparatorChar);
		}

		string name = _fileSystem.Execute.Path.GetFileName(itemPath);
		return EnumerationOptionsHelper.MatchesPreparedPattern(
			       _fileSystem.Execute,
			       enumerationOptions,
			       name,
			       preparedSearchPattern) ||
		       (_fileSystem.Execute.IsNetFramework &&
		        SearchPatternMatchesFileExtensionOnNetFramework(
			        searchPattern,
			        _fileSystem.Execute.Path.GetExtension(name)));
	}

	/// <inheritdoc cref="IStorage.GetContainer(IStorageLocation)" />
	[return: NotNullIfNotNull("location")]
	public IStorageContainer? GetContainer(IStorageLocation? location)
	{
		if (location == null)
		{
			return null;
		}

#if FEATURE_FILESYSTEM_RANDOMACCESS
		_fileSystem.SafeFileHandleRegistry.ReleaseClosedHandles();
#endif
		IStorageLocation? resolvedLocation = ResolveDirectoryLinks(location);
		if (resolvedLocation != null &&
		    _containers.TryGetValue(resolvedLocation, out IStorageContainer? container))
		{
			return container;
		}

		return NullContainer.New(_fileSystem);
	}

	/// <inheritdoc cref="IStorage.GetDrive(string?)" />
	public IStorageDrive? GetDrive(string? driveName)
	{
		if (string.IsNullOrWhiteSpace(driveName))
		{
			return null;
		}

		if (!driveName.IsUncPath(_fileSystem))
		{
			driveName = _fileSystem.Execute.Path.GetPathRoot(driveName);

			if (string.IsNullOrEmpty(driveName))
			{
				return null;
			}
		}

		driveName = driveName.RemoveNtDeviceAliasPrefix(_fileSystem.Execute);

		// The usual roots are already in the normalized form of a drive name, so the lookup needs no new drive.
		if (IsNormalizedDriveName(driveName))
		{
			return _drives.GetValueOrDefault(driveName);
		}

		DriveInfoMock drive = DriveInfoMock.New(driveName, _fileSystem);
		return _drives.GetValueOrDefault(drive.GetName());
	}

	private bool IsNormalizedDriveName(string driveName)
		=> _fileSystem.Execute.IsWindows
			? driveName.Length == 3 && driveName[1] == ':' && driveName[2] == '\\' && char.IsLetter(driveName[0])
			: driveName.Length == 1 && driveName[0] == '/';

	/// <inheritdoc cref="IStorage.GetDrives()" />
	public IEnumerable<IStorageDrive> GetDrives()
		=> _drives.Values;

	/// <inheritdoc cref="IStorage.GetLocation(string?, string?)" />
	[return: NotNullIfNotNull("path")]
	public IStorageLocation? GetLocation(string? path, string? friendlyName = null)
	{
		if (path == null)
		{
			return null;
		}

		IStorageDrive? drive = _fileSystem.Storage.GetDrive(path);
		if (drive == null &&
		    !path.IsUncPath(_fileSystem))
		{
			drive = _fileSystem.Storage.MainDrive;
		}

		string fullPath;
		if (path.IsUncPath(_fileSystem) &&
		    _fileSystem.Execute is { IsNetFramework: true } or { IsWindows: false } &&
		    path.LastIndexOf(_fileSystem.Execute.Path.DirectorySeparatorChar, StringComparison.Ordinal) <= 2)
		{
			fullPath = path;
		}
		else
		{
			fullPath = path.GetFullPathOrWhiteSpace(_fileSystem);
		}

		return InMemoryLocation.New(_fileSystem, drive, fullPath, path);
	}

	/// <inheritdoc cref="IStorage.GetOrAddDrive(string)" />
	[return: NotNullIfNotNull("driveName")]
	public IStorageDrive? GetOrAddDrive(string? driveName)
	{
		if (driveName == null)
		{
			return null;
		}

		DriveInfoMock drive = DriveInfoMock.New(driveName, _fileSystem);
		return _drives.GetOrAdd(drive.GetName(), _ =>
		{
			IStorageLocation rootLocation =
				InMemoryLocation.New(_fileSystem, drive, drive.GetName());
			_containers.TryAdd(rootLocation,
				InMemoryContainer.NewDirectory(rootLocation, _fileSystem));
			return drive;
		});
	}

	/// <inheritdoc cref="IStorage.GetOrCreateContainer" />
	public IStorageContainer GetOrCreateContainer(
		IStorageLocation location,
		Func<IStorageLocation, MockFileSystem, IStorageContainer> containerGenerator,
		IFileSystemExtensibility? fileSystemExtensibility = null)
	{
		IStorageLocation resolvedLocation = ResolveDirectoryLinksOrThrow(location);
		// The closure of `GetOrAdd` is allocated when the method is entered, so an existing container is looked up
		// before.
		if (_containers.TryGetValue(resolvedLocation, out IStorageContainer? existingContainer))
		{
			return existingContainer;
		}

		if (!ReferenceEquals(resolvedLocation, location))
		{
			ThrowIfParentIsLinkToNonDirectory(location, containerGenerator);
		}

		return AddContainer(resolvedLocation, location, containerGenerator, fileSystemExtensibility);
	}

	/// <summary>
	///     The real file system creates the missing directories of the given path, but cannot create one where a
	///     symbolic link to a missing directory exists, so it never creates the target of such a link. A link to a file
	///     is not a directory either.
	/// </summary>
	private void ThrowIfParentIsLinkToNonDirectory(IStorageLocation location,
		Func<IStorageLocation, MockFileSystem, IStorageContainer> containerGenerator)
	{
		IStorageLocation child = location;
		for (IStorageLocation? parent = location.GetParent();
		     parent != null;
		     child = parent, parent = parent.GetParent())
		{
			IStorageContainer container = GetContainer(parent);
			if (container.LinkTarget != null)
			{
				int remainingLinks = StorageExtensions.GetMaxSymbolicLinks(_fileSystem.Execute);
				IStorageLocation? target = ResolveLinks(parent, ref remainingLinks);
				if (target == null)
				{
					throw ExceptionFactory.DirectoryNotFound(location.FullPath);
				}

				if (!_containers.TryGetValue(target, out IStorageContainer? targetContainer))
				{
					throw ExceptionFactory.DirectoryNotFound(
						GetFailingPathBelowMissingLinkTarget(location, child, target, containerGenerator));
				}

				if (targetContainer.Type != FileSystemTypes.Directory)
				{
					throw ExceptionFactory.DirectoryNotFound(location.FullPath);
				}

				return;
			}

			if (container is not NullContainer)
			{
				return;
			}
		}
	}

	/// <summary>
	///     Unix creates the missing directories top-down and names the first one that fails, which is the directory
	///     below the link. Windows, file creation and a link target below a file (<c>ENOTDIR</c> before any directory
	///     is created) name the requested path.
	/// </summary>
	private string GetFailingPathBelowMissingLinkTarget(IStorageLocation location,
		IStorageLocation locationBelowLink, IStorageLocation target,
		Func<IStorageLocation, MockFileSystem, IStorageContainer> containerGenerator)
		=> !_fileSystem.Execute.IsWindows &&
		   containerGenerator == (Func<IStorageLocation, MockFileSystem, IStorageContainer>)
		   InMemoryContainer.NewDirectory &&
		   !IsBelowFile(target)
			? locationBelowLink.FullPath
			: location.FullPath;

	private IStorageContainer AddContainer(
		IStorageLocation location,
		IStorageLocation givenLocation,
		Func<IStorageLocation, MockFileSystem, IStorageContainer> containerGenerator,
		IFileSystemExtensibility? fileSystemExtensibility)
	{
		ChangeDescription? fileSystemChange = null;
		IStorageContainer container = _containers.GetOrAdd(location,
			loc =>
			{
				IStorageContainer container =
					containerGenerator.Invoke(loc, _fileSystem);
				(fileSystemExtensibility as FileSystemExtensibility)?
					.CopyMetadataTo(container.Extensibility);
				if (container.Type == FileSystemTypes.Directory)
				{
					CreateParents(_fileSystem, loc);
				}
				else
				{
					IStorageLocation? parentLocation = loc.GetParent();
					if (parentLocation is { IsRooted: false } &&
					    (!_containers.TryGetValue(parentLocation, out IStorageContainer? parentContainer) ||
					     parentContainer is { Type: FileSystemTypes.File, LinkTarget: null, }))
					{
						throw ExceptionFactory.DirectoryNotFound(givenLocation.FullPath);
					}
				}

				CheckAndAdjustParentDirectoryTimes(loc);

				using (container.RequestAccess(FileAccess.Write, FileShare.ReadWrite))
				{
					fileSystemChange = _fileSystem.ChangeHandler.NotifyPendingChange(
						WatcherChangeTypes.Created,
						container.Type,
						ToNotifyFilters(container.Type),
						location);
				}

				return container;
			});
		_fileSystem.ChangeHandler.NotifyCompletedChange(fileSystemChange);
		return container;
	}

	/// <inheritdoc cref="IStorage.GetVersionInfo(IStorageLocation)" />
	public FileVersionInfoContainer? GetVersionInfo(IStorageLocation location)
	{
		foreach (var (glob, usePath, container) in _fileVersions)
		{
			if ((usePath && glob.IsMatch(location.FullPath.Replace('\\', '/'))) ||
			    (!usePath &&
			     glob.IsMatch(_fileSystem.Execute.Path.GetFileName(location.FriendlyName))))
			{
				return container;
			}
		}

		return null;
	}

	/// <inheritdoc cref="IStorage.Move(IStorageLocation, IStorageLocation, bool, bool)" />
	public IStorageLocation? Move(IStorageLocation source,
		IStorageLocation destination,
		bool overwrite = false,
		bool recursive = false)
	{
		IStorageLocation givenSource = source;
		IStorageLocation givenDestination = destination;
		source = ResolveDirectoryLinksOrThrow(source);
		destination = ResolveDirectoryLinksOrThrow(destination);
		ThrowIfParentDoesNotExist(destination, _ => ExceptionFactory.DirectoryNotFound());
		ThrowIfMoveDestinationIsBelowFile(givenSource, source, destination, givenDestination, overwrite);
		ThrowIfDirectoryIsMovedIntoItself(source, destination);

		IStorageLocation? movedLocation = MoveInternal(source, destination, overwrite, recursive);
		return ReferenceEquals(movedLocation, destination) ? givenDestination : movedLocation;
	}

	/// <inheritdoc cref="IStorage.Replace(IStorageLocation, IStorageLocation, IStorageLocation?, bool)" />
	public IStorageLocation? Replace(IStorageLocation source,
		IStorageLocation destination,
		IStorageLocation? backup,
		bool ignoreMetadataErrors = false)
	{
		IStorageLocation givenDestination = destination;
		source = ResolveDirectoryLinksOrThrow(source);
		destination = ResolveDirectoryLinksOrThrow(destination);
		backup = backup == null ? null : ResolveDirectoryLinksOrThrow(backup);
		if (_fileSystem.Execute.IsWindows)
		{
			ThrowIfUnreachable(destination, () => ExceptionFactory.DirectoryNotFound());
		}

		if (!_containers.TryGetValue(source,
			out IStorageContainer? sourceContainer))
		{
			return null;
		}

		if (!_fileSystem.Execute.IsWindows &&
		    !_containers.ContainsKey(destination))
		{
			ThrowIfReplaceDestinationIsUnreachableOnUnix(source, sourceContainer,
				destination, backup);
		}

		if (!_containers.TryGetValue(destination,
			out IStorageContainer? destinationContainer))
		{
			return null;
		}

		if (sourceContainer.Type != FileSystemTypes.File ||
		    destinationContainer.Type != FileSystemTypes.File)
		{
			throw ExceptionFactory.AccessToPathDenied(source.FullPath);
		}

		ThrowIfReplaceSourceIsDestination(source, sourceContainer, destination, destinationContainer);

		if (backup != null)
		{
			ThrowIfUnreachable(backup, () => ReplaceBackupIsUnreachable(backup));
		}

		ThrowIfReplaceCrossesDrives(source, destination, backup);

		using (_ = sourceContainer.RequestAccess(
			FileAccess.ReadWrite,
			FileShare.None,
			ignoreMetadataErrors: ignoreMetadataErrors,
			ignoreFileShare: true))
		{
			using (_ = destinationContainer.RequestAccess(
				FileAccess.ReadWrite,
				FileShare.None,
				ignoreMetadataErrors: ignoreMetadataErrors,
				ignoreFileShare: true))
			{
				bool isReplaced = _fileSystem.Execute.IsWindows
					? ReplaceInSteps(source, destination, backup, sourceContainer)
					: ReplaceAtOnce(source, destination, backup, sourceContainer);
				return isReplaced ? givenDestination : null;
			}
		}
	}

	/// <summary>
	///     Windows renames the destination away (to the backup) before it renames the source to its place, so concurrent
	///     readers see the destination missing for a short time, but never the source and the destination missing at once.
	/// </summary>
	private bool ReplaceInSteps(IStorageLocation source, IStorageLocation destination,
		IStorageLocation? backup, IStorageContainer sourceContainer)
	{
		(IStorageContainer? replacedDestination, bool isBackedUp) =
			_containers.ChangeWithState((destination, backup), static (containers, locations) =>
			{
				if (!containers.TryGetValue(locations.destination,
					out IStorageContainer? existingDestinationContainer))
				{
					return (null, false);
				}

				containers.Remove(locations.destination);
				bool isBackedUp = locations.backup != null &&
				                  containers.TryAdd(locations.backup, existingDestinationContainer);
				return ((IStorageContainer?)existingDestinationContainer, isBackedUp);
			});

		if (replacedDestination is not { } existingDestination)
		{
			return false;
		}

		CompleteReplacedDestination(destination, isBackedUp ? backup : null, sourceContainer,
			existingDestination);

		IStorageContainer? replacingSource =
			_containers.ChangeWithState((source, destination), static (containers, locations) =>
			{
				if (!containers.TryGetValue(locations.source,
					out IStorageContainer? existingSourceContainer))
				{
					return null;
				}

				containers.Remove(locations.source);
				containers.TryAdd(locations.destination, existingSourceContainer);
				return (IStorageContainer?)existingSourceContainer;
			});

		if (replacingSource is not { } existingSource)
		{
			return false;
		}

		CompleteReplacingSource(source, destination, sourceContainer, existingSource, existingDestination);
		return true;
	}

	/// <summary>
	///     Unix links the destination to the backup and renames the source over the destination, so concurrent readers
	///     never see the destination missing.
	/// </summary>
	private bool ReplaceAtOnce(IStorageLocation source, IStorageLocation destination,
		IStorageLocation? backup, IStorageContainer sourceContainer)
	{
		(IStorageContainer? replacedDestination, IStorageContainer? replacingSource, bool isBackedUp) =
			_containers.ChangeWithState((source, destination, backup), static (containers, locations) =>
			{
				if (!containers.TryGetValue(locations.destination,
					    out IStorageContainer? existingDestinationContainer) ||
				    !containers.TryGetValue(locations.source, out IStorageContainer? existingSourceContainer))
				{
					return (null, null, false);
				}

				containers.Remove(locations.destination);
				containers.Remove(locations.source);
				bool isBackedUp = locations.backup != null &&
				                  containers.TryAdd(locations.backup, existingDestinationContainer);
				containers.TryAdd(locations.destination, existingSourceContainer);
				return ((IStorageContainer?)existingDestinationContainer,
					(IStorageContainer?)existingSourceContainer, isBackedUp);
			});

		if (replacedDestination is not { } existingDestination || replacingSource is not { } existingSource)
		{
			return false;
		}

		CompleteReplacedDestination(destination, isBackedUp ? backup : null, sourceContainer, existingDestination);
		CompleteReplacingSource(source, destination, sourceContainer, existingSource, existingDestination);
		return true;
	}

	/// <summary>
	///     Windows cannot move the replacing file or the replaced file to another drive and changes nothing.
	/// </summary>
	private void ThrowIfReplaceCrossesDrives(IStorageLocation source, IStorageLocation destination,
		IStorageLocation? backup)
	{
		if (!_fileSystem.Execute.IsWindows)
		{
			return;
		}

		if (backup != null && backup.Drive != destination.Drive)
		{
			throw ExceptionFactory.ReplaceUnableToRemoveReplaced();
		}

		if (source.Drive != destination.Drive)
		{
			throw ExceptionFactory.ReplaceUnableToMoveReplacement();
		}
	}

	/// <summary>
	///     Unix refuses to replace a file with itself, also through a hard link. macOS also compares the paths
	///     case-insensitively.
	/// </summary>
	private void ThrowIfReplaceSourceIsDestination(IStorageLocation source,
		IStorageContainer sourceContainer,
		IStorageLocation destination,
		IStorageContainer destinationContainer)
	{
		if (_fileSystem.Execute.IsMac &&
		    source.FullPath.Equals(destination.FullPath, StringComparison.OrdinalIgnoreCase))
		{
			throw ExceptionFactory.ReplaceSourceMustBeDifferentThanDestination(source.FullPath,
				destination.FullPath);
		}

		if (!_fileSystem.Execute.IsWindows &&
		    ReferenceEquals(GetAccessKey(sourceContainer), GetAccessKey(destinationContainer)))
		{
			throw ExceptionFactory.ReplaceSourceMustBeDifferentThanDestination(source.FullPath,
				destination.FullPath);
		}
	}

	/// <summary>
	///     The replaced destination was stored at the <paramref name="backup" />, or removed when it is
	///     <see langword="null" />.
	/// </summary>
	private void CompleteReplacedDestination(IStorageLocation destination,
		IStorageLocation? backup,
		IStorageContainer sourceContainer,
		IStorageContainer existingDestinationContainer)
	{
		if (backup != null)
		{
			existingDestinationContainer.UpdateLocation(backup);
			if (_fileSystem.Execute.IsWindows &&
			    sourceContainer.Type == FileSystemTypes.File)
			{
				existingDestinationContainer.Attributes |= FileAttributes.Archive;
			}

			int destinationBytesLength =
				existingDestinationContainer.GetBytes().Length;
			destination.Drive?.ChangeUsedBytes(-1 * destinationBytesLength);
			backup.Drive?.ChangeUsedBytes(destinationBytesLength);
		}
		else
		{
			existingDestinationContainer.Unlink();
		}
	}

	private void CompleteReplacingSource(IStorageLocation source,
		IStorageLocation destination,
		IStorageContainer sourceContainer,
		IStorageContainer existingSourceContainer,
		IStorageContainer existingDestinationContainer)
	{
		int sourceBytesLength = existingSourceContainer.GetBytes().Length;
		source.Drive?.ChangeUsedBytes(-1 * sourceBytesLength);
		destination.Drive?.ChangeUsedBytes(sourceBytesLength);
		ApplyReplacedDestinationMetadata(sourceContainer,
			existingSourceContainer, existingDestinationContainer);
		existingSourceContainer.UpdateLocation(destination);
	}

	private void ApplyReplacedDestinationMetadata(IStorageContainer sourceContainer,
		IStorageContainer existingSourceContainer,
		IStorageContainer existingDestinationContainer)
	{
		if (_fileSystem.Execute.IsWindows &&
		    sourceContainer.Type == FileSystemTypes.File)
		{
			FileAttributes targetAttributes =
				existingDestinationContainer.Attributes |
				FileAttributes.Archive;
			if (existingSourceContainer.Attributes.HasFlag(FileAttributes
				.ReadOnly))
			{
				targetAttributes |= FileAttributes.ReadOnly;
			}

			existingSourceContainer.Attributes = targetAttributes;

			existingSourceContainer.CreationTime.Set(
				existingDestinationContainer.CreationTime.Get(
					DateTimeKind.Utc),
				DateTimeKind.Utc);
		}
	}

#if FEATURE_FILESYSTEM_LINK
	/// <inheritdoc cref="IStorage.ResolveLinkTarget(IStorageLocation, bool)" />
	public IStorageLocation? ResolveLinkTarget(
		IStorageLocation location,
		bool returnFinalTarget = false
	)
	{
		if (!_containers.TryGetValue(ResolveDirectoryLinksOrThrow(location),
			    out IStorageContainer? initialContainer)
		    || initialContainer.LinkTarget == null)
		{
			return null;
		}

		IStorageLocation? nextLocation = GetLinkTargetLocation(location, initialContainer.LinkTarget);
		IStorageContainer container = GetContainer(nextLocation);
		if (container is NullContainer)
		{
			return nextLocation;
		}

		ThrowOnLinkTypeChange(initialContainer, location, container);

		if (returnFinalTarget && container.LinkTarget != null)
		{
			nextLocation = ResolveFinalLinkTarget(container, nextLocation, location);
		}

		// Windows returns the path of the opened final target, in which every link is resolved.
		if (returnFinalTarget && _fileSystem.Execute.IsWindows && nextLocation != null &&
		    GetContainer(nextLocation) is not NullContainer)
		{
			nextLocation = ResolveDirectoryLinks(nextLocation) ?? nextLocation;
		}

		return nextLocation;
	}
#endif

	/// <inheritdoc cref="IStorage.ResolveDirectoryLinks(IStorageLocation)" />
	public IStorageLocation? ResolveDirectoryLinks(IStorageLocation location)
	{
		if (!_fileSystem.HasSymbolicLinks)
		{
			return location;
		}

		int remainingLinks = StorageExtensions.GetMaxSymbolicLinks(_fileSystem.Execute);
		return ResolveParentLinks(location, ref remainingLinks);
	}

	/// <inheritdoc
	///     cref="IStorage.TryAddContainer(IStorageLocation, Func{IStorageLocation, MockFileSystem, IStorageContainer}, out IStorageContainer?)" />
	public bool TryAddContainer(
		IStorageLocation location,
		Func<IStorageLocation, MockFileSystem, IStorageContainer> containerGenerator,
		[NotNullWhen(true)] out IStorageContainer? container)
	{
		IStorageLocation givenLocation = location;
		location = ResolveDirectoryLinksOrThrow(location);
		IStorageLocation? parentLocation = location.GetParent();
		if (parentLocation is { IsRooted: false } &&
		    !_containers.ContainsKey(parentLocation))
		{
			throw ExceptionFactory.DirectoryNotFound(givenLocation.FullPath);
		}

		if (IsParentFile(location))
		{
			throw ExceptionFactory.DirectoryNotFound(givenLocation.FriendlyName);
		}

		ChangeDescription? fileSystemChange = null;

		container = _containers.GetOrAdd(location,
			_ =>
			{
				IStorageContainer container =
					containerGenerator(location, _fileSystem);
				using (container.RequestAccess(FileAccess.Write, FileShare.ReadWrite))
				{
					fileSystemChange = _fileSystem.ChangeHandler.NotifyPendingChange(
						WatcherChangeTypes.Created,
						container.Type,
						ToNotifyFilters(container.Type),
						location);
				}

				CheckAndAdjustParentDirectoryTimes(location);
				return container;
			});

		#pragma warning disable S2583 // False positive: the factory of `GetOrAdd` sets `fileSystemChange` when it creates the container.
		if (fileSystemChange != null)
		{
			_fileSystem.ChangeHandler.NotifyCompletedChange(fileSystemChange);
			return true;
		}
		#pragma warning restore S2583

		container = null;
		return false;
	}

	/// <inheritdoc cref="IStorage.TryGetFileAccess(IStorageContainer,FileAccess,FileShare,bool,bool,out FileHandle?)" />
	public bool TryGetFileAccess(
		IStorageContainer container,
		FileAccess access,
		FileShare share,
		bool deleteAccess,
		bool ignoreFileShare,
		[NotNullWhen(true)] out FileHandle? fileHandle)
	{
#if FEATURE_FILESYSTEM_RANDOMACCESS
		_fileSystem.SafeFileHandleRegistry.ReleaseClosedHandles();
#endif
		object key = GetAccessKey(container);
		lock (_fileHandlesLock)
		{
			_fileHandles.TryGetValue(key, out FileHandle? first);
			for (FileHandle? handle = first; handle != null; handle = handle.Next)
			{
				if (!handle.GrantAccess(access, share, deleteAccess, ignoreFileShare))
				{
					fileHandle = null;
					return false;
				}
			}

			fileHandle = new FileHandle(_fileSystem, key, _releaseAccess,
				access, share, deleteAccess)
			{
				IsRegistered = true,
				Next = first,
			};
			if (first != null)
			{
				first.Previous = fileHandle;
			}

			_fileHandles[key] = fileHandle;
			return true;
		}
	}

	private static object GetAccessKey(IStorageContainer container)
		=> (container as InMemoryContainer)?.AccessKey ?? container;

	private void ReleaseAccess(FileHandle fileHandle)
	{
		lock (_fileHandlesLock)
		{
			if (!fileHandle.IsRegistered)
			{
				return;
			}

			fileHandle.IsRegistered = false;
			if (fileHandle.Next != null)
			{
				fileHandle.Next.Previous = fileHandle.Previous;
			}

			if (fileHandle.Previous != null)
			{
				fileHandle.Previous.Next = fileHandle.Next;
			}
			else if (fileHandle.Next != null)
			{
				_fileHandles[fileHandle.AccessKey] = fileHandle.Next;
			}
			else
			{
				_fileHandles.Remove(fileHandle.AccessKey);
			}

			fileHandle.Next = null;
			fileHandle.Previous = null;
		}
	}

	#endregion

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"directories: {_containers.Count(x => x.Value.Type == FileSystemTypes.Directory)}, files: {_containers.Count(x => x.Value.Type == FileSystemTypes.File)}";

	/// <summary>
	///     Register a file version.
	/// </summary>
	internal void AddFileVersion(string globPattern, FileVersionInfoContainer container)
	{
		_fileVersions.Add((
			GlobPattern.Parse(globPattern, !_fileSystem.Execute.IsLinux),
			globPattern.IndexOfAny([
				_fileSystem.Execute.Path.DirectorySeparatorChar,
				_fileSystem.Execute.Path.AltDirectorySeparatorChar,
			]) >= 0,
			container));
	}

	/// <summary>
	///     Returns an ordered list of all stored containers.
	/// </summary>
	internal IReadOnlyList<IStorageContainer> GetContainers()
		=> _containers
			.OrderBy(x => x.Key.FullPath)
			.Select(x => x.Value)
			.ToList();

	/// <summary>
	///     Removes the drive with the given <paramref name="driveName" />.
	/// </summary>
	internal IStorageDrive? RemoveDrive(string driveName)
	{
		_drives.TryRemove(driveName, out IStorageDrive? drive);
		return drive;
	}

	private void CheckAndAdjustParentDirectoryTimes(IStorageLocation location)
	{
		IStorageContainer? parentContainer = GetContainer(location.GetParent());
		if (parentContainer != null && parentContainer is not NullContainer)
		{
			if (!_fileSystem.Execute.IsWindows &&
			    parentContainer.Attributes.HasFlag(FileAttributes.ReadOnly))
			{
				throw ExceptionFactory.AccessToPathDenied(location.FullPath);
			}

#if FEATURE_FILESYSTEM_UNIXFILEMODE
			try
			{
				using (parentContainer.RequestAccess(FileAccess.Write, FileShare.ReadWrite))
				{
					TimeAdjustments timeAdjustment = TimeAdjustments.LastWriteTime;
					if (_fileSystem.Execute.IsWindows)
					{
						timeAdjustment |= TimeAdjustments.LastAccessTime;
					}

					parentContainer.AdjustTimes(timeAdjustment);
				}
			}
			catch (UnauthorizedAccessException)
			{
				// On Unix, if the parent directory is not writable, we include the child path in the exception.
				throw ExceptionFactory.AccessDenied(location.FullPath);
			}
#else
			using (parentContainer.RequestAccess(FileAccess.Write, FileShare.ReadWrite,
				onBehalfOfLocation: location))
			{
				TimeAdjustments timeAdjustment = TimeAdjustments.LastWriteTime;
				if (_fileSystem.Execute.IsWindows)
				{
					timeAdjustment |= TimeAdjustments.LastAccessTime;
				}

				parentContainer.AdjustTimes(timeAdjustment);
			}
#endif
		}
	}

	private void CreateParents(MockFileSystem fileSystem, IStorageLocation location)
	{
		List<string> parents = [];
		string? parent = fileSystem.Execute.Path.GetDirectoryName(
			location.FullPath.TrimEnd(fileSystem.Execute.Path.DirectorySeparatorChar,
				fileSystem.Execute.Path.AltDirectorySeparatorChar));
		while (!string.IsNullOrEmpty(parent))
		{
			parents.Add(parent);
			parent = fileSystem.Execute.Path.GetDirectoryName(parent);
		}

		parents.Reverse();

		List<IStorageAccessHandle> accessHandles = [];
		try
		{
			foreach (string parentPath in parents)
			{
				ChangeDescription? fileSystemChange = null;
				IStorageLocation parentLocation =
					_fileSystem.Storage.GetLocation(parentPath);
				IStorageContainer parentContainer = _containers.GetOrAdd(parentLocation,
					loc =>
					{
						IStorageContainer container =
							InMemoryContainer.NewDirectory(loc, _fileSystem);

						accessHandles.Add(container.RequestAccess(FileAccess.Write,
							FileShare.ReadWrite));
						fileSystemChange =
							fileSystem.ChangeHandler.NotifyPendingChange(
								WatcherChangeTypes.Created,
								container.Type,
								ToNotifyFilters(container.Type),
								parentLocation);
						return container;
					});
				fileSystem.ChangeHandler.NotifyCompletedChange(fileSystemChange);
				if (parentContainer is { Type: FileSystemTypes.File, LinkTarget: null, })
				{
					throw fileSystem.Execute.IsWindows
						? ExceptionFactory.CannotCreateFileAsAlreadyExists(fileSystem.Execute,
							parentLocation.FullPath)
						: ExceptionFactory.DirectoryNotFound(location.FullPath);
				}
			}
		}
		finally
		{
			foreach (IStorageAccessHandle accessHandle in accessHandles)
			{
				accessHandle.Dispose();
			}
		}
	}

#pragma warning disable MA0202 // Branches differ only in XML doc comments
#if NETSTANDARD2_1
	/// <summary>
	///     Checks, if the <paramref name="item" /> should be included during enumeration, depending on the
	///     <paramref name="directoryPath" /> to enumerate and the <paramref name="enumerationOptions" />.
	/// </summary>
	/// <remarks>
	///     <see cref="EnumerationOptions.RecurseSubdirectories" />:<br />
	///     If not set, only items directly in <paramref name="directoryPath" /> are included
	///     <para />
	///     <see cref="EnumerationOptions.AttributesToSkip" />:<br />
	///     If set, only items with the given attributes are included
	///     <para />
	///     If a directory that is recursed into is not granted access by the <see cref="AccessControlStrategy" />:<br />
	///     When <see cref="EnumerationOptions.IgnoreInaccessible" /> is set, the directory and its content are ignored,
	///     otherwise this method throws an <see cref="UnauthorizedAccessException" />.
	/// </remarks>
	/// <exception cref="UnauthorizedAccessException">
	///     When a directory that is recursed into is not granted access by the
	///     <see cref="AccessControlStrategy" /> and <see cref="EnumerationOptions.IgnoreInaccessible" /> is not set to
	///     <see langword="true" />.
	/// </exception>
#else
	/// <summary>
	///     Checks, if the <paramref name="item" /> should be included during enumeration, depending on the
	///     <paramref name="directoryPath" /> to enumerate and the <paramref name="enumerationOptions" />.
	/// </summary>
	/// <remarks>
	///     <see cref="EnumerationOptions.RecurseSubdirectories" />:<br />
	///     If not set, only items directly in <paramref name="directoryPath" /> are included
	///     <para />
	///     <see cref="EnumerationOptions.MaxRecursionDepth" />:<br />
	///     If set, only items within the given value of recursion are included
	///     <para />
	///     <see cref="EnumerationOptions.AttributesToSkip" />:<br />
	///     If set, only items with the given attributes are included
	///     <para />
	///     If a directory that is recursed into is not granted access by the <see cref="AccessControlStrategy" />:<br />
	///     When <see cref="EnumerationOptions.IgnoreInaccessible" /> is set, the directory and its content are ignored,
	///     otherwise this method throws an <see cref="UnauthorizedAccessException" />.
	/// </remarks>
	/// <exception cref="UnauthorizedAccessException">
	///     When a directory that is recursed into is not granted access by the
	///     <see cref="AccessControlStrategy" /> and <see cref="EnumerationOptions.IgnoreInaccessible" /> is not set to
	///     <see langword="true" />.
	/// </exception>
#endif
#pragma warning restore MA0202
	private bool IncludeItemInEnumeration(
		KeyValuePair<IStorageLocation, IStorageContainer> item,
		string directoryPath,
		EnumerationOptions enumerationOptions,
		Dictionary<string, bool> accessibleAncestors)
	{
		string? parentPath = GetParentPath(item.Key.FullPath, directoryPath);
		if (parentPath == null)
		{
			return false;
		}

#if !NETSTANDARD2_1
		int recursionDepth = 0;
#endif
		if (!parentPath.Equals(directoryPath,
			_fileSystem.Execute.StringComparisonMode))
		{
#if NETSTANDARD2_1
			#pragma warning disable S1066 // The other targets also check the recursion depth in the enclosing branch.
			if (!enumerationOptions.RecurseSubdirectories)
			{
				return false;
			}
			#pragma warning restore S1066
#else
			recursionDepth = CountSeparators(parentPath, directoryPath.Length);
			if (!enumerationOptions.RecurseSubdirectories ||
			    recursionDepth > enumerationOptions.MaxRecursionDepth)
			{
				return false;
			}
#endif
		}

#if NET8_0_OR_GREATER
		FileAttributes defaultAttributeToSkip = FileAttributes.None;
#else
		FileAttributes defaultAttributeToSkip = 0;
#endif
		if (enumerationOptions.AttributesToSkip != defaultAttributeToSkip &&
		    item.Value.Attributes.HasFlag(enumerationOptions.AttributesToSkip))
		{
			return false;
		}

		// Like the real file system, only the directories that are opened for listing require access,
		// not the listed items themselves.
		bool isRecursedInto = item.Value.Type == FileSystemTypes.Directory &&
		                      enumerationOptions.RecurseSubdirectories
#if !NETSTANDARD2_1
		                      && recursionDepth < enumerationOptions.MaxRecursionDepth
#endif
			;
		if (isRecursedInto &&
		    !IsAccessGrantedDuringEnumeration(item.Key.FullPath, item.Value.Extensibility,
			    enumerationOptions))
		{
			return false;
		}

		return AreAncestorsAccessible(parentPath, directoryPath, enumerationOptions, accessibleAncestors);
	}

	/// <summary>
	///     Most enumerated items are direct children of the <paramref name="directoryPath" />, which contains their
	///     <paramref name="itemPath" />, so their parent path does not need to be resolved.
	/// </summary>
	private string? GetParentPath(string itemPath, string directoryPath)
	{
		char separator = _fileSystem.Execute.Path.DirectorySeparatorChar;
		// `GetDirectoryName` returns no parent for the share of a UNC path.
		bool isUncPath = directoryPath.Length >= 2 &&
		                 directoryPath[0] == separator &&
		                 directoryPath[1] == separator;
		int start = directoryPath.Length;
		if (start > 0 && directoryPath[start - 1] != separator)
		{
			start++;
		}

		int end = itemPath.Length;
		while (end > start && itemPath[end - 1] == separator)
		{
			end--;
		}

		if (!isUncPath && end > start && itemPath.AsSpan(start, end - start).IndexOf(separator) < 0)
		{
			return directoryPath;
		}

		return _fileSystem.Execute.Path.GetDirectoryName(itemPath.TrimEnd(separator));
	}

	private bool AreAncestorsAccessible(string parentPath,
		string directoryPath,
		EnumerationOptions enumerationOptions,
		Dictionary<string, bool> accessibleAncestors)
	{
		for (string? ancestorPath = parentPath;
		     ancestorPath != null && !ancestorPath.Equals(directoryPath,
			     _fileSystem.Execute.StringComparisonMode);
		     ancestorPath = _fileSystem.Execute.Path.GetDirectoryName(ancestorPath))
		{
			// Resolving the ancestor is expensive and the same for all its descendants.
			if (!accessibleAncestors.TryGetValue(ancestorPath, out bool isAccessible))
			{
				IStorageContainer ancestor = GetContainer(GetLocation(ancestorPath));
				isAccessible = IsAccessGrantedDuringEnumeration(ancestorPath, ancestor.Extensibility,
					enumerationOptions);
				accessibleAncestors[ancestorPath] = isAccessible;
			}

			if (!isAccessible)
			{
				return false;
			}
		}

		return true;
	}

#if !NETSTANDARD2_1
	private int CountSeparators(string path, int startIndex)
	{
		char separator = _fileSystem.Execute.Path.DirectorySeparatorChar;
		int count = 0;
		for (int i = startIndex; i < path.Length; i++)
		{
			if (path[i] == separator)
			{
				count++;
			}
		}

		return count;
	}
#endif

	/// <summary>
	///     Groups all descendants of the <paramref name="location" /> by the full path of their parent, so that a
	///     recursive move scans the containers once instead of once per moved directory.
	/// </summary>
	private Dictionary<string, List<IStorageLocation>> GetDescendantsByParent(IStorageLocation location)
	{
#if FEATURE_FILESYSTEM_RANDOMACCESS
		_fileSystem.SafeFileHandleRegistry.ReleaseClosedHandles();
#endif
		char separator = _fileSystem.Execute.Path.DirectorySeparatorChar;
		string fullPath = location.FullPath;
		string prefix = fullPath.Length > 0 && fullPath[fullPath.Length - 1] == separator
			? fullPath
			: fullPath + separator;
		Dictionary<string, List<IStorageLocation>> descendantsByParent = new(
			_fileSystem.Execute.StringComparisonMode == StringComparison.Ordinal
				? StringComparer.Ordinal
				: StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<IStorageLocation, IStorageContainer> item in _containers)
		{
			IStorageLocation key = item.Key;
			string path = key.FullPath;
			if (path.Length > prefix.Length &&
			    path.StartsWith(prefix, _fileSystem.Execute.StringComparisonMode) &&
			    !key.Equals(location))
			{
				int end = path.Length;
				while (end > prefix.Length && path[end - 1] == separator)
				{
					end--;
				}

				string parentPath = path.Substring(0, path.AsSpan(0, end).LastIndexOf(separator));
				if (!descendantsByParent.TryGetValue(parentPath, out List<IStorageLocation>? children))
				{
					children = [];
					descendantsByParent.Add(parentPath, children);
				}

				children.Add(key);
			}
		}

		return descendantsByParent;
	}

	/// <summary>
	///     Returns the direct children of the <paramref name="location" /> ordered by their full path.
	/// </summary>
	private static List<IStorageLocation> GetDirectChildren(IStorageLocation location,
		Dictionary<string, List<IStorageLocation>> descendantsByParent, char separator)
	{
		if (!descendantsByParent.TryGetValue(location.FullPath.TrimEnd(separator),
			out List<IStorageLocation>? children))
		{
			return [];
		}

		children.Sort((x, y) => string.CompareOrdinal(x.FullPath, y.FullPath));
		return children;
	}

	private bool IsAccessGrantedDuringEnumeration(string fullPath,
		IFileSystemExtensibility extensibility,
		EnumerationOptions enumerationOptions)
	{
		if (_fileSystem.AccessControlStrategy.IsAccessGranted(fullPath, extensibility,
			AccessRequest.Get(FileAccess.Read, isDelete: false)))
		{
			return true;
		}

		if (!enumerationOptions.IgnoreInaccessible)
		{
			throw ExceptionFactory.AccessToPathDenied(fullPath);
		}

		return false;
	}

	private IStorageLocation? MoveInternal(IStorageLocation source,
		IStorageLocation destination,
		bool overwrite,
		bool recursive)
	{
		if (!_containers.TryGetValue(source,
			out IStorageContainer? container))
		{
			return null;
		}

		ValidateMoveHandle(container, source.FullPath);

		if (_containers.TryGetValue(destination, out IStorageContainer? destinationContainer) &&
		    !ReferenceEquals(destinationContainer, container) &&
		    ReferenceEquals(GetAccessKey(destinationContainer), GetAccessKey(container)))
		{
			// Both names are hard links to the same file: `rename()` does nothing, while Windows removes the source name.
			if (!_fileSystem.Execute.IsWindows)
			{
				return destination;
			}

			overwrite = true;
		}

		ThrowIfDirectoryIsMovedOntoItself(container, source, destination);

		Dictionary<string, List<IStorageLocation>>? descendantsByParent = null;
		int entryCount = 1;
		// A file has no children, and enumerating them would scan all containers once per moved file.
		if (container.Type != FileSystemTypes.File)
		{
			descendantsByParent = GetDescendantsByParent(source);
			foreach (List<IStorageLocation> descendants in descendantsByParent.Values)
			{
				entryCount += descendants.Count;
			}
		}

		List<PendingMove> moves = new(entryCount);
		List<IStorageAccessHandle> accessHandles = new(entryCount);
		try
		{
			CollectMoves(source, destination, container, recursive, container.Type,
				moves, accessHandles, descendantsByParent, isMovedWithAncestor: false);
			bool isMoved = container.Type == FileSystemTypes.File && source.Drive != destination.Drive
				? MoveFileToOtherDrive(source, destination, container, overwrite)
				: MoveAll(source, moves, overwrite, container.Type);
			if (!isMoved)
			{
				return source;
			}

			foreach (PendingMove move in moves)
			{
				_fileSystem.ChangeHandler.NotifyCompletedChange(move.Change);
			}

			return destination;
		}
		finally
		{
			for (int i = accessHandles.Count - 1; i >= 0; i--)
			{
				accessHandles[i].Dispose();
			}
		}
	}

	/// <summary>
	///     Requests the access to the <paramref name="source" /> and all its descendants and notifies their pending moves,
	///     children before their directory, so that a held handle or a throwing callback stops the move before anything
	///     is moved.
	/// </summary>
	private void CollectMoves(IStorageLocation source,
		IStorageLocation destination,
		IStorageContainer container,
		bool recursive,
		FileSystemTypes sourceType,
		List<PendingMove> moves,
		List<IStorageAccessHandle> accessHandles,
		Dictionary<string, List<IStorageLocation>>? descendantsByParent,
		bool isMovedWithAncestor)
	{
		List<IStorageLocation> children = [];
		if (container.Type != FileSystemTypes.File)
		{
			// Change callbacks run during the collection and could create entries beneath a directory that is not
			// collected yet.
			if (descendantsByParent == null ||
			    (isMovedWithAncestor && _fileSystem.ChangeHandler.HasChangeCallbacks))
			{
				descendantsByParent = GetDescendantsByParent(source);
			}

			children = GetDirectChildren(source, descendantsByParent,
				_fileSystem.Execute.Path.DirectorySeparatorChar);
		}

		if (children.Count > 0 && !recursive)
		{
			throw ExceptionFactory.DirectoryNotEmpty(_fileSystem.Execute, source.FullPath);
		}

		accessHandles.Add(container.RequestAccess(FileAccess.Write, FileShare.None,
			ignoreFileShare: true,
			hResult: sourceType == FileSystemTypes.Directory ? -2147024891 : -2147024864));

		foreach (IStorageLocation child in children)
		{
			if (_containers.TryGetValue(child, out IStorageContainer? childContainer))
			{
				ValidateMoveHandle(childContainer, child.FullPath);
				CollectMoves(child, _fileSystem.GetMoveLocation(child, source, destination),
					childContainer, recursive: true, sourceType, moves, accessHandles,
					descendantsByParent, isMovedWithAncestor: true);
			}
		}

		ChangeDescription change = _fileSystem.ChangeHandler.NotifyPendingChange(WatcherChangeTypes.Renamed,
			container.Type,
			ToNotifyFilters(container.Type),
			destination,
			source);
		change.IsMovedWithAncestor = isMovedWithAncestor;
		moves.Add(new PendingMove(source, destination, change));
	}

	/// <summary>
	///     Publishes all <paramref name="moves" /> in a single step, so that concurrent readers see either none or all of
	///     them, like a rename on the real file system.
	/// </summary>
	/// <returns><see langword="false" />, when the <paramref name="source" /> no longer exists.</returns>
	private bool MoveAll(IStorageLocation source, List<PendingMove> moves, bool overwrite,
		FileSystemTypes sourceType)
	{
		List<IStorageContainer>? replaced = null;
		bool isMoved = _containers.Change(containers =>
		{
			if (!containers.ContainsKey(source))
			{
				return false;
			}

			// A move whose source no longer exists keeps no container and is skipped.
			for (int i = 0; i < moves.Count; i++)
			{
				PendingMove move = moves[i];
				if (containers.TryGetValue(move.Source, out IStorageContainer? container))
				{
					moves[i] = move.WithContainer(move.Destination, container);
				}
			}

			// Throws before the first modification, as the containers are modified in place.
			ThrowIfMoveDestinationExists(containers, moves, overwrite, sourceType);

			foreach (PendingMove move in moves)
			{
				if (move.Container != null)
				{
					containers.Remove(move.Source);
				}
			}

			for (int i = 0; i < moves.Count; i++)
			{
				PendingMove move = moves[i];
				if (move.Container == null)
				{
					continue;
				}

				IStorageLocation destination = move.Destination;
				if (containers.TryGetValue(destination, out IStorageContainer? existingContainer))
				{
					// macOS keeps the name of the replaced file, while Windows stores the name of the moved one.
					if (_fileSystem.Execute.IsMac &&
					    containers.TryGetKey(destination, out IStorageLocation? existingKey))
					{
						destination = existingKey;
						moves[i] = move.WithContainer(destination, move.Container);
					}

					(replaced ??= []).Add(existingContainer);
					containers.Remove(destination);
				}

				containers.TryAdd(destination, move.Container);
			}

			return true;
		});

		if (!isMoved)
		{
			return false;
		}

		if (replaced != null)
		{
			foreach (IStorageContainer replacedContainer in replaced)
			{
				replacedContainer.Unlink();
			}
		}

		foreach (PendingMove move in moves)
		{
			if (move.Container != null)
			{
				CompleteMove(move.Source, move.Destination, move.Container);
			}
		}

		return true;
	}

	/// <summary>
	///     A destination only blocks the move when it is not moved away itself, e.g. when only the casing of a name changes
	///     on a case-insensitive file system.
	/// </summary>
	private void ThrowIfMoveDestinationExists(ContainerDictionary.Editor containers,
		List<PendingMove> moves, bool overwrite, FileSystemTypes sourceType)
	{
		if (overwrite)
		{
			return;
		}

		HashSet<IStorageLocation>? movedSources = null;
		foreach (PendingMove move in moves)
		{
			if (move.Container == null || !containers.ContainsKey(move.Destination))
			{
				continue;
			}

			movedSources ??= [..moves.Where(m => m.Container != null).Select(m => m.Source)];
			if (!movedSources.Contains(move.Destination))
			{
				throw CannotMoveOntoExistingEntry(sourceType);
			}
		}
	}

	/// <summary>
	///     A move to another drive copies the file and only deletes the source afterwards, so concurrent readers see both
	///     files for a short time, but never neither.
	/// </summary>
	private bool MoveFileToOtherDrive(IStorageLocation source, IStorageLocation destination,
		IStorageContainer container, bool overwrite)
	{
		// The copy fails on a full drive before anything is moved, so the space is reserved before the move.
		int bytesLength = container.GetBytes().Length;
		destination.Drive?.ChangeUsedBytes(bytesLength);
		IStorageContainer? replaced;
		try
		{
			replaced = _containers.Change(containers =>
			{
				if (!containers.TryGetValue(destination, out IStorageContainer? existingContainer))
				{
					containers.TryAdd(destination, container);
					return null;
				}

				if (!overwrite)
				{
					throw CannotMoveOntoExistingEntry(FileSystemTypes.File);
				}

				containers.Remove(destination);
				containers.TryAdd(destination, container);
				return existingContainer;
			});
		}
		catch (Exception)
		{
			destination.Drive?.ChangeUsedBytes(-1 * bytesLength);
			throw;
		}

		replaced?.Unlink();
		_containers.TryRemove(source, out _);
		CompleteMove(source, destination, container, isDestinationSpaceReserved: true);
		return true;
	}

	private void CompleteMove(IStorageLocation source, IStorageLocation destination,
		IStorageContainer container, bool isDestinationSpaceReserved = false)
	{
		container.UpdateLocation(destination);
		int bytesLength = container.GetBytes().Length;
		source.Drive?.ChangeUsedBytes(-1 * bytesLength);
		if (!isDestinationSpaceReserved)
		{
			destination.Drive?.ChangeUsedBytes(bytesLength);
		}

		if (_fileSystem.Execute.IsWindows &&
		    container.Type == FileSystemTypes.File)
		{
			container.Attributes |= FileAttributes.Archive;
		}
	}

	private IOException CannotMoveOntoExistingEntry(FileSystemTypes sourceType)
	{
		int hResult = -2147024891;
		if (sourceType != FileSystemTypes.Directory)
		{
			hResult = _fileSystem.Execute.IsWindows ? -2147024713 : 17;
		}

		return ExceptionFactory.CannotCreateFileWhenAlreadyExists(hResult);
	}

	private void ThrowIfDirectoryIsMovedOntoItself(IStorageContainer container,
		IStorageLocation source,
		IStorageLocation destination)
	{
		if (container.Type == FileSystemTypes.Directory &&
		    source.FullPath.Equals(destination.FullPath, _fileSystem.Execute.IsNetFramework
			    ? StringComparison.OrdinalIgnoreCase
			    : StringComparison.Ordinal))
		{
			throw ExceptionFactory.MoveSourceMustBeDifferentThanDestination();
		}
	}

#if FEATURE_FILESYSTEM_LINK
	private IStorageLocation? ResolveFinalLinkTarget(
		IStorageContainer container,
		IStorageLocation containerLocation,
		IStorageLocation originalLocation
	)
	{
		int maxResolveLinks = _fileSystem.Execute.IsWindows ? 63 : 40;
		IStorageLocation nextLocation = containerLocation;

		for (int i = 1; i < maxResolveLinks; i++)
		{
			if (container.LinkTarget == null)
			{
				break;
			}

			nextLocation = GetLinkTargetLocation(nextLocation, container.LinkTarget);
			IStorageContainer nextContainer = GetContainer(nextLocation);
			if (nextContainer is NullContainer)
			{
				return nextLocation;
			}

			ThrowOnLinkTypeChange(container, originalLocation, nextContainer);

			container = nextContainer;
		}

		if (container.LinkTarget != null)
		{
			throw ExceptionFactory.FileNameCannotBeResolved(
				originalLocation.FullPath, _fileSystem.Execute.IsWindows ? -2147022975 : -2146232800
			);
		}

		return nextLocation;
	}

	private void ThrowOnLinkTypeChange(
		IStorageContainer previous,
		IStorageLocation previousLocation,
		IStorageContainer next
	)
	{
		if (!_fileSystem.Execute.IsWindows)
		{
			return;
		}

		if (previous.Type == next.Type)
		{
			return;
		}

		switch (previous.Type)
		{
			case FileSystemTypes.File:
				throw ExceptionFactory.AccessDenied(previousLocation.FullPath);
			case FileSystemTypes.Directory:
				throw ExceptionFactory.InvalidDirectoryName(previousLocation.FullPath);
		}
	}
#endif

	/// <summary>
	///     When you use the asterisk wildcard character in <paramref name="searchPattern" /> and you specify a three-character
	///     file extension, for example, "*.txt", this method also returns files with extensions that begin with the specified
	///     extension.
	/// </summary>
	/// <remarks>
	///     For example, the search pattern "*.xls" returns both "book.xls" and "book.xlsx". This behavior only occurs if an
	///     asterisk is used in the search pattern and the file extension provided is exactly three characters. If you use the
	///     question mark wildcard character somewhere in the search pattern, this method returns only files that match the
	///     specified file extension exactly.
	///     <para />
	///     <see href="https://learn.microsoft.com/en-us/dotnet/api/system.io.directory.enumeratefiles?view=netframework-4.8" />
	/// </remarks>
	private static bool SearchPatternMatchesFileExtensionOnNetFramework(string searchPattern,
		string extension)
		=> searchPattern.Length == 5 &&
		   searchPattern.StartsWith("*.", StringComparison.Ordinal) &&
		   extension.StartsWith(searchPattern.Substring(1), StringComparison.OrdinalIgnoreCase);

	private void ThrowIfHeldOpenOnUnix(IStorageContainer container, IStorageLocation location)
	{
		if (_fileSystem.Execute.IsWindows)
		{
			return;
		}

		bool isHeldOpen;
		lock (_fileHandlesLock)
		{
			isHeldOpen = _fileHandles.ContainsKey(GetAccessKey(container));
		}

		if (isHeldOpen)
		{
			throw ExceptionFactory.ProcessCannotAccessTheFile(location.FullPath,
				-2147024864);
		}
	}

	/// <summary>
	///     Windows rejects the move into the own subtree with an invalid parameter, or with denied access when the
	///     destination is nested deeper, while .NET on Unix rejects an existing destination before <c>rename</c> fails
	///     with <c>EINVAL</c>.
	/// </summary>
	private void ThrowIfDirectoryIsMovedIntoItself(IStorageLocation source,
		IStorageLocation destination)
	{
		char separator = _fileSystem.Execute.Path.DirectorySeparatorChar;
		string sourcePath = source.FullPath.TrimEnd(separator);
		string destinationPath = destination.FullPath;
		if (destinationPath.Length <= sourcePath.Length + 1 ||
		    destinationPath[sourcePath.Length] != separator ||
		    !destinationPath.StartsWith(sourcePath, _fileSystem.Execute.StringComparisonMode) ||
		    !_containers.TryGetValue(source, out IStorageContainer? container) ||
		    container.Type != FileSystemTypes.Directory)
		{
			return;
		}

		if (_fileSystem.Execute.IsWindows)
		{
			throw destination.GetParent() is { } destinationParent && source.Equals(destinationParent)
				? ExceptionFactory.MoveDirectoryIntoItself(_fileSystem.Execute)
				: ExceptionFactory.IOAccessDenied(source.FullPath);
		}

		throw _containers.ContainsKey(destination)
			? ExceptionFactory.MoveDestinationAlreadyExists(destination.FullPath)
			: ExceptionFactory.MoveDirectoryIntoItself(_fileSystem.Execute);
	}

	/// <summary>
	///     On Unix, .NET checks the source first, then unlinks the backup and only afterwards fails for the destination.
	/// </summary>
	private void ThrowIfReplaceDestinationIsUnreachableOnUnix(IStorageLocation source,
		IStorageContainer sourceContainer,
		IStorageLocation destination,
		IStorageLocation? backup)
	{
		if (sourceContainer.Type != FileSystemTypes.File)
		{
			throw ExceptionFactory.AccessToPathDenied(source.FullPath);
		}

		if (backup != null && IsBelowFile(backup))
		{
			throw ExceptionFactory.DirectoryNotFound(backup.FullPath);
		}

		if (IsBelowFile(destination))
		{
			throw ExceptionFactory.DirectoryNotFound();
		}

		ThrowIfParentDoesNotExist(destination, _ =>
		{
			if (backup == null)
			{
				return ExceptionFactory.FileNotFound();
			}

			ThrowIfParentDoesNotExist(backup,
				_ => ExceptionFactory.DirectoryNotFound(backup.FullPath));
			return ExceptionFactory.DirectoryNotFound(destination.FullPath);
		});
	}

	/// <summary>
	///     The closest existing ancestor of <paramref name="location" /> is a file, so the path cannot be resolved.
	/// </summary>
	private bool IsBelowFile(IStorageLocation location)
	{
		IStorageLocation? ancestor = location.GetParent();
		while (ancestor != null)
		{
			if (_containers.TryGetValue(ancestor, out IStorageContainer? container))
			{
				return container.Type == FileSystemTypes.File;
			}

			ancestor = ancestor.GetParent();
		}

		return false;
	}

	private IOException ReplaceBackupIsUnreachable(IStorageLocation backup)
		=> _fileSystem.Execute.IsWindows
			? ExceptionFactory.ReplaceUnableToRemoveReplaced()
			: ExceptionFactory.DirectoryNotFound(backup.FullPath);

	private void ThrowIfUnreachable(IStorageLocation location,
		Func<IOException> exceptionCallback)
	{
		ThrowIfParentDoesNotExist(location, _ => exceptionCallback());
		if (IsBelowFile(location))
		{
			throw exceptionCallback();
		}
	}

	private IStorageLocation ResolveDirectoryLinksOrThrow(IStorageLocation location)
		=> ResolveDirectoryLinks(location) ??
		   throw StorageExtensions.TooManySymbolicLinks(_fileSystem.Execute, location.FullPath);

	private IStorageLocation? ResolveParentLinks(IStorageLocation location, ref int remainingLinks)
	{
		IStorageLocation? parent = location.GetParent();
		if (parent == null)
		{
			return location;
		}

		IStorageLocation? resolvedParent = ResolveLinks(parent, ref remainingLinks);
		if (resolvedParent == null)
		{
			return null;
		}

		if (ReferenceEquals(resolvedParent, parent))
		{
			return location;
		}

		string name = _fileSystem.Execute.Path.GetFileName(
			location.FullPath.TrimEnd(_fileSystem.Execute.Path.DirectorySeparatorChar));
		return InMemoryLocation.New(_fileSystem, resolvedParent.Drive,
			_fileSystem.Execute.Path.Combine(resolvedParent.FullPath, name),
			location.FriendlyName);
	}

	/// <summary>
	///     Resolves the symbolic links in all components of the <paramref name="location" />, including the last one.
	///     Relative link targets are resolved from the directory of the link.
	/// </summary>
	private IStorageLocation? ResolveLinks(IStorageLocation location, ref int remainingLinks)
	{
		IStorageLocation? resolved = ResolveParentLinks(location, ref remainingLinks);
		while (resolved != null &&
		       _containers.TryGetValue(resolved, out IStorageContainer? container) &&
		       container.LinkTarget != null)
		{
			if (remainingLinks-- == 0)
			{
				return null;
			}

			resolved = ResolveParentLinks(GetLinkTargetLocation(resolved, container.LinkTarget),
				ref remainingLinks);
		}

		return resolved;
	}

	/// <summary>
	///     A relative link target is joined to the directory of the link.
	/// </summary>
	private IStorageLocation GetLinkTargetLocation(IStorageLocation link, string linkTarget)
		=> GetLocation(_fileSystem.Execute.Path.Combine(link.GetParent()?.FullPath ?? link.FullPath,
			linkTarget));

	/// <summary>
	///     A parent reached through a directory symbolic link to a file is a file, which the real file system rejects as
	///     a missing directory (<c>ERROR_PATH_NOT_FOUND</c> on Windows, <c>ENOTDIR</c> on Unix).
	/// </summary>
	private bool IsParentFile(IStorageLocation location)
		=> location.GetParent() is { } parent &&
		   _containers.TryGetValue(parent, out IStorageContainer? container) &&
		   container.Type == FileSystemTypes.File;

	/// <summary>
	///     Windows rejects a destination below a file with <c>ERROR_INVALID_PARAMETER</c>. Unix reports it without a
	///     path, except that a file moved with <paramref name="overwrite" /> names the destination, and a directory
	///     fails with an <see cref="IOException" /> naming the source.
	/// </summary>
	private void ThrowIfMoveDestinationIsBelowFile(IStorageLocation givenSource, IStorageLocation source,
		IStorageLocation destination, IStorageLocation givenDestination, bool overwrite)
	{
		if (!IsParentFile(destination))
		{
			return;
		}

		if (_fileSystem.Execute.IsWindows)
		{
			throw ExceptionFactory.MoveDestinationBelowFile();
		}

		if (_containers.TryGetValue(source, out IStorageContainer? sourceContainer) &&
		    sourceContainer.Type == FileSystemTypes.Directory)
		{
			throw ExceptionFactory.MoveDirectoryBelowFile(givenSource.FullPath);
		}

		throw overwrite
			? ExceptionFactory.DirectoryNotFound(givenDestination.FullPath)
			: ExceptionFactory.DirectoryNotFound();
	}

	private void ThrowIfParentDoesNotExist(IStorageLocation location,
		Func<IStorageLocation, IOException>
			exceptionCallback)
	{
		IStorageLocation? parentLocation = location.GetParent();
		if (parentLocation != null &&
		    !string.Equals(
			    _fileSystem.Execute.Path.GetPathRoot(parentLocation.FullPath),
			    parentLocation.FullPath,
			    _fileSystem.Execute.StringComparisonMode) &&
		    !_containers.ContainsKey(parentLocation))
		{
			throw exceptionCallback(parentLocation);
		}
	}

	/// <summary>
	///     The source of a copy is the final target of a symbolic link.
	/// </summary>
	private bool TryGetCopySource(IStorageLocation source,
		[NotNullWhen(true)] out IStorageContainer? container)
	{
		if (!_containers.TryGetValue(ResolveDirectoryLinksOrThrow(source), out container))
		{
			return false;
		}

		if (container.LinkTarget == null)
		{
			return true;
		}

		IStorageLocation targetLocation = source;
		container = this.FollowSymbolicLinks(_fileSystem, container, ref targetLocation);
		if (container is NullContainer)
		{
			this.ThrowIfLinkTargetDirectoryIsInvalid(_fileSystem, source, targetLocation);
			return false;
		}

		return true;
	}

	/// <summary>
	///     Copying over an existing file overwrites that file instead of replacing it, so handles and streams that hold
	///     it open see the copied content. On Unix, .NET opens the destination with <see cref="FileShare.None" />, so the
	///     copy fails while anything holds the file open.
	/// </summary>
	private bool TryGetCopyDestination(IStorageContainer source, IStorageLocation destination,
		bool overwrite, [NotNullWhen(true)] out IStorageContainer? container)
	{
		if (overwrite &&
		    _containers.TryGetValue(destination, out IStorageContainer? existingContainer))
		{
			// The destination is a hard link to the source, which the copy holds open for reading.
			if (!ReferenceEquals(existingContainer, source) &&
			    ReferenceEquals(GetAccessKey(existingContainer), GetAccessKey(source)))
			{
				throw ExceptionFactory.ProcessCannotAccessTheFile(destination.FullPath,
					-2147024864);
			}

			if (existingContainer is { Type: FileSystemTypes.File, LinkTarget: null, } &&
			    !ReferenceEquals(existingContainer, source))
			{
				ThrowIfHeldOpenOnUnix(existingContainer, destination);

				// macOS clones the source to a new file, so other hard links keep the previous content.
				if (!(_fileSystem.Execute.IsMac &&
				      existingContainer is InMemoryContainer { HasOtherLinks: true }))
				{
					existingContainer.AdjustTimes(TimeAdjustments.All);
					container = existingContainer;
					return true;
				}
			}

			if (_containers.TryRemove(destination, out IStorageContainer? removed))
			{
				removed.Unlink();
			}
		}

		container = InMemoryContainer.NewFile(destination, _fileSystem);
		return _containers.TryAdd(destination, container);
	}

	private static NotifyFilters ToNotifyFilters(FileSystemTypes type)
		=> type == FileSystemTypes.Directory
			? NotifyFilters.DirectoryName
			: NotifyFilters.FileName;

	private static void ValidateContainerType(
		FileSystemTypes actualType,
		FileSystemTypes expectedType,
		Execute execute,
		IStorageLocation location)
	{
		if (actualType != expectedType)
		{
			if (expectedType == FileSystemTypes.Directory)
			{
				throw execute.IsWindows
					? ExceptionFactory.InvalidDirectoryName(location.FullPath)
					: ExceptionFactory.DirectoryNotFound(location.FullPath);
			}

			if (expectedType == FileSystemTypes.File)
			{
				throw ExceptionFactory.AccessToPathDenied(location.FullPath);
			}
		}
	}

	private void ValidateDeleteHandle(IStorageContainer container, string fullPath)
	{
		if (!_fileSystem.Execute.IsWindows || container.Type != FileSystemTypes.Directory)
		{
			return;
		}

		string? currentDirectory
			= _fileSystem.Directory.GetCurrentDirectory().NormalizePath(_fileSystem);

		string currentDirectoryWithSeparator
			= ResolveCurrentDirectory(currentDirectory) + _fileSystem.Path.DirectorySeparatorChar;

		string fullPathWithSeparator = fullPath + _fileSystem.Path.DirectorySeparatorChar;

		if (currentDirectoryWithSeparator.StartsWith(
				fullPathWithSeparator, _fileSystem.Execute.StringComparisonMode
			))
		{
			throw ExceptionFactory.FileSharingViolation(currentDirectory);
		}
	}

	/// <summary>
	///     Windows holds the current directory open as the directory it resolves to, which is compared with the
	///     resolved path of a deleted or moved directory.
	/// </summary>
	private string ResolveCurrentDirectory(string currentDirectory)
	{
		if (!_fileSystem.HasSymbolicLinks)
		{
			return currentDirectory;
		}

		int remainingLinks = StorageExtensions.GetMaxSymbolicLinks(_fileSystem.Execute);
		IStorageLocation location = GetLocation(currentDirectory);
		IStorageLocation? resolved = ResolveLinks(location, ref remainingLinks);
		return resolved == null || ReferenceEquals(resolved, location)
			? currentDirectory
			: resolved.FullPath;
	}

	private void ValidateMoveHandle(IStorageContainer container, string fullPath)
	{
		if (!_fileSystem.Execute.IsWindows || container.Type != FileSystemTypes.Directory)
		{
			return;
		}

		// Runs for every moved directory, so the paths are compared without appending a separator to them.
		string currentDirectory = ResolveCurrentDirectory(CurrentDirectory.NormalizePath(_fileSystem));
		if (currentDirectory.Equals(fullPath, _fileSystem.Execute.StringComparisonMode))
		{
			throw ExceptionFactory.FileSharingViolation();
		}

		if (currentDirectory.Length > fullPath.Length &&
		    currentDirectory[fullPath.Length] == _fileSystem.Execute.Path.DirectorySeparatorChar &&
		    currentDirectory.StartsWith(fullPath, _fileSystem.Execute.StringComparisonMode))
		{
			throw ExceptionFactory.IOAccessDenied(fullPath);
		}
	}

	private static void ValidateExpression(string expression)
	{
		if (expression.Contains('\0', StringComparison.Ordinal))
		{
			throw ExceptionFactory.PathHasIllegalCharacters(expression);
		}
	}

	private readonly struct PendingMove
	{
		public PendingMove(IStorageLocation source, IStorageLocation destination,
			ChangeDescription change, IStorageContainer? container = null)
		{
			Source = source;
			Destination = destination;
			Change = change;
			Container = container;
		}

		public ChangeDescription Change { get; }

		/// <summary>
		///     The moved container, once <see cref="MoveAll" /> found it at the <see cref="Source" />.
		/// </summary>
		public IStorageContainer? Container { get; }

		public IStorageLocation Destination { get; }
		public IStorageLocation Source { get; }

		public PendingMove WithContainer(IStorageLocation destination, IStorageContainer container)
			=> new(Source, destination, Change, container);
	}
}
