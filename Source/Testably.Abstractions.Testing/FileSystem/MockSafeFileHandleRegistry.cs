#if FEATURE_FILESYSTEM_RANDOMACCESS
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Keeps track of the <see cref="SafeFileHandle" />s that the <see cref="MockFileSystem" /> created itself in
///     <see cref="IFile.OpenHandle(string, FileMode, FileAccess, FileShare, FileOptions, long)" />.
///     <para />
///     A <see cref="SafeFileHandle" /> is sealed and wraps an operating system handle, so the mock cannot create one
///     that a real syscall would accept. Instead it hands out a handle with a synthetic value and remembers which file
///     that value stands for, which is the same indirection that <see cref="SafeFileHandleStrategy" /> provides for
///     handles created outside of the <see cref="MockFileSystem" />.
/// </summary>
internal sealed class MockSafeFileHandleRegistry
{
	/// <summary>
	///     Synthetic handle values start far above any plausible file descriptor or handle value, so that a mock handle
	///     which is accidentally passed to a real syscall fails with an invalid-handle error rather than addressing an
	///     unrelated file.
	/// </summary>
	private const long FirstHandleValue = 0x4000_0000L;

	/// <summary>
	///     Shared by all <see cref="MockFileSystem" />s, so that no two mock handles have the same value.
	/// </summary>
	private static long _lastHandleValue = FirstHandleValue - 1;

	private const FileOptions ValidFileOptions = FileOptions.WriteThrough |
	                                             FileOptions.Asynchronous |
	                                             FileOptions.RandomAccess |
	                                             FileOptions.DeleteOnClose |
	                                             FileOptions.SequentialScan |
	                                             FileOptions.Encrypted |
#if NET9_0_OR_GREATER
	                                             (FileOptions)0x02000000 | // BackupOrRestore, accepted since .NET 9
#endif
	                                             (FileOptions)0x20000000; // NoBuffering

	private readonly List<Entry> _entries = [];
	private readonly MockFileSystem _fileSystem;

	/// <summary>
	///     Looks up handles by reference instead of by their value, and does not keep them alive, so that a handle
	///     which is never disposed is still released once it is collected.
	///     Created on first use (under the lock), as it is costly to collect and most mocks never create a handle.
	/// </summary>
	private ConditionalWeakTable<SafeFileHandle, Entry>? _handles;
#if NET9_0_OR_GREATER
	private readonly System.Threading.Lock _lock = new();
#else
	private readonly object _lock = new();
#endif
	/// <summary>
	///     Deletions waiting for the last handle to the file to close.
	/// </summary>
	private readonly List<Entry> _pendingDeletes = [];

	private volatile bool _hasWork;
	private bool _sweeping;

	internal MockSafeFileHandleRegistry(MockFileSystem fileSystem)
	{
		_fileSystem = fileSystem;
	}

	internal SafeFileHandle Open(string path,
		FileMode mode,
		FileAccess access,
		FileShare share,
		FileOptions options,
		long preallocationSize)
	{
		IStorageLocation location = _fileSystem.Storage.GetLocation(
			ValidateArguments(path, mode, access, share, options, preallocationSize));
		IStorageContainer container =
			FileModeHelper.GetFileContainer(_fileSystem, location, mode, access,
				out IStorageLocation fileLocation);

		// `deleteAccess` marks a delete *operation* — `FileHandle.GrantAccess` requires every other handle to have
		// been opened with `FileShare.Delete` on Windows — so it is not what `FileOptions.DeleteOnClose` means.
		// Opening for deletion-on-close is an ordinary open; the deletion happens when the handle closes.
		IStorageAccessHandle accessLock = container.RequestAccess(access, share);

		if (mode is FileMode.Create or FileMode.Truncate)
		{
			try
			{
				container.WriteBytes([]);
			}
			catch
			{
				accessLock.Dispose();
				throw;
			}
		}

		return Register(handle => new Entry(
			new WeakReference<SafeFileHandle>(handle),
			new SafeFileHandleMock(location.FullPath, mode, share),
			accessLock,
			// `DeleteOnClose` removes the opened file on Windows, which is the target of a symbolic link, but
			// unlinks the opened path on Unix.
			_fileSystem.Execute.IsWindows ? fileLocation : location,
			container,
			access,
			options));
	}

#if FEATURE_FILE_OPENNULLHANDLE
	/// <summary>
	///     Opens a handle to the null device, which discards everything written to it and returns no data when read.
	///     <para />
	///     Only on Windows it cannot seek, as <c>/dev/null</c> accepts <c>lseek</c> on Linux and macOS.
	/// </summary>
	internal SafeFileHandle OpenNullHandle()
	{
		IStorageLocation location = InMemoryLocation.New(_fileSystem, null,
			_fileSystem.Execute.IsWindows ? @"\\.\NUL" : "/dev/null");
		return Register(handle => new Entry(
			new WeakReference<SafeFileHandle>(handle),
			new SafeFileHandleMock(location.FullPath, FileMode.Open, FileShare.ReadWrite),
			FileHandle.Ignore,
			location,
			NullContainer.NewNullDevice(_fileSystem),
			FileAccess.ReadWrite,
			FileOptions.None,
			CanSeek: !_fileSystem.Execute.IsWindows));
	}
#endif

	private SafeFileHandle Register(Func<SafeFileHandle, Entry> createEntry)
	{
		lock (_lock)
		{
			IntPtr value = new(Interlocked.Increment(ref _lastHandleValue));
			SafeFileHandle handle = new(value, ownsHandle: false);
			Entry entry = createEntry(handle);
			_entries.Add(entry);
			(_handles ??= new ConditionalWeakTable<SafeFileHandle, Entry>()).Add(handle, entry);
			_hasWork = true;
			return handle;
		}
	}

	/// <summary>
	///     A handle refers to the file that was opened, not to its name, so one this registry created resolves to the
	///     container it was opened on. Only a handle from elsewhere, which carries nothing but a path, is looked up by
	///     name.
	/// </summary>
	internal (IStorageContainer Container, FileAccess Access) GetContainer(SafeFileHandle handle)
	{
		if (Resolve(handle) is { } entry)
		{
			return (entry.Container, entry.Access);
		}

		SafeFileHandleMock mock = MapForeign(handle);
		IStorageContainer container = _fileSystem.Storage
			.GetContainer(_fileSystem.Storage.GetLocation(mock.Path)
				.ThrowExceptionIfNotFound(_fileSystem));
		return (container, FileAccess.ReadWrite);
	}

	/// <summary>
	///     Returns the entry of a handle this registry created, or <see langword="null" /> for a foreign handle.
	/// </summary>
	internal Entry? Find(SafeFileHandle handle)
		=> Resolve(handle);

	internal SafeFileHandleMock Map(SafeFileHandle handle)
		=> Resolve(handle)?.Mock ?? MapForeign(handle);

	/// <summary>
	///     <see cref="SafeFileHandle" /> is sealed, so the mock cannot be notified when one is closed. Instead, the
	///     storage calls this before it answers whether a file exists or may be opened, which is where a closed handle
	///     becomes observable.
	/// </summary>
	/// <remarks>
	///     A closed handle is released here, together with its share lock and any deletion it requested, and nothing
	///     here throws: a real file system also ignores a delete-on-close that fails, so one that an interception vetoes
	///     is ignored as well instead of surfacing from an unrelated call.
	/// </remarks>
	internal void ReleaseClosedHandles()
	{
		if (!_hasWork)
		{
			return;
		}

		List<Entry> released = [];
		lock (_lock)
		{
			if (_sweeping)
			{
				return;
			}

			for (int i = _entries.Count - 1; i >= 0; i--)
			{
				if (!_entries[i].Handle.TryGetTarget(out SafeFileHandle? handle) ||
				    handle.IsClosed)
				{
					released.Add(_entries[i]);
					_entries.RemoveAt(i);
				}
			}

			if (released.Count == 0 && _pendingDeletes.Count == 0)
			{
				return;
			}

			_sweeping = true;
		}

		try
		{
			foreach (Entry entry in released)
			{
				Release(entry);
			}

			// Windows removes the file once the last handle to it closes.
			_pendingDeletes.RemoveAll(IsDeletedOrGone);
		}
		finally
		{
			lock (_lock)
			{
				_sweeping = false;
				_hasWork = _entries.Count > 0 || _pendingDeletes.Count > 0;
			}
		}
	}

	private bool IsDeletedOrGone(Entry pending)
	{
		if (!ReferenceEquals(_fileSystem.Storage.GetContainer(pending.Location),
			pending.Container))
		{
			return true;
		}

		// Exclusive access is only granted when nothing else, handle or stream, holds the file.
		if (!_fileSystem.Storage.TryGetFileAccess(pending.Container, FileAccess.ReadWrite,
			FileShare.None, deleteAccess: false, ignoreFileShare: false,
			out FileHandle? probe))
		{
			return false;
		}

		probe.Dispose();
		TryDelete(pending.Location);
		return true;
	}

	private void Release(Entry entry)
	{
		entry.AccessLock.Dispose();
		if (!entry.Options.HasFlag(FileOptions.DeleteOnClose))
		{
			return;
		}

		if (_fileSystem.Execute.IsWindows)
		{
			_pendingDeletes.Add(entry);
		}
		else
		{
			// Unix unlinks the name that was opened as soon as this handle closes, whatever else still holds
			// the file open.
			TryDelete(entry.Location);
		}
	}

	private SafeFileHandleMock MapForeign(SafeFileHandle handle)
	{
		if (handle.IsClosed)
		{
			throw ExceptionFactory.HandleIsClosed();
		}

		return _fileSystem.SafeFileHandleStrategy.MapSafeFileHandle(handle);
	}

	private Entry? Resolve(SafeFileHandle handle)
	{
		if (handle is null)
		{
			throw new ArgumentNullException(nameof(handle));
		}

		lock (_lock)
		{
			if (_handles != null && _handles.TryGetValue(handle, out Entry? entry))
			{
				if (handle.IsClosed)
				{
					throw ExceptionFactory.HandleIsClosed();
				}

				return entry;
			}

			return null;
		}
	}

	private void TryDelete(IStorageLocation location)
	{
		try
		{
			_fileSystem.Storage.DeleteContainer(location, FileSystemTypes.File);
		}
		catch (Exception)
		{
			// The name or its directory is gone, a directory now has the name, or an interception vetoed the deletion.
		}
	}

	/// <summary>
	///     Validates in the order of the runtime's <c>FileStreamHelpers.ValidateArguments</c>, so that a call with more
	///     than one invalid argument reports the same one.
	/// </summary>
	private string ValidateArguments(string path,
		FileMode mode,
		FileAccess access,
		FileShare share,
		FileOptions options,
		long preallocationSize)
	{
		path = path.EnsureValidFormat(_fileSystem, nameof(path), includeIsEmptyCheck: true);

		if (mode is < FileMode.CreateNew or > FileMode.Append)
		{
			throw ExceptionFactory.EnumValueOutOfRange(nameof(mode));
		}

		if (access is < FileAccess.Read or > FileAccess.ReadWrite)
		{
			throw ExceptionFactory.EnumValueOutOfRange(nameof(access));
		}

		FileShare shareWithoutInheritable = share & ~FileShare.Inheritable;
		if (shareWithoutInheritable is < FileShare.None or > (FileShare.ReadWrite | FileShare.Delete))
		{
			throw ExceptionFactory.EnumValueOutOfRange(nameof(share));
		}

		if ((options & ~ValidFileOptions) != 0)
		{
			throw ExceptionFactory.EnumValueOutOfRange(nameof(options));
		}

		if (preallocationSize < 0)
		{
			throw ExceptionFactory.NonNegativeNumberRequired(nameof(preallocationSize));
		}

		FileModeHelper.ThrowIfInvalidModeAccess(mode, access);

		if (preallocationSize > 0)
		{
			if (!access.HasFlag(FileAccess.Write))
			{
				throw ExceptionFactory.PreallocationRequiresWriteAccess(access);
			}

			if (mode is not (FileMode.Create or FileMode.CreateNew))
			{
				throw ExceptionFactory.PreallocationRequiresNewFile(mode);
			}
		}

		return path;
	}

	internal sealed record Entry(
		WeakReference<SafeFileHandle> Handle,
		SafeFileHandleMock Mock,
		IStorageAccessHandle AccessLock,
		IStorageLocation Location,
		IStorageContainer Container,
		FileAccess Access,
		FileOptions Options,
		bool CanSeek = true);
}
#endif
