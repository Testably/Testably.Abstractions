using System;
using System.IO;

namespace Testably.Abstractions.Testing.Storage;

internal sealed class FileHandle : IStorageAccessHandle
{
	public static IStorageAccessHandle Ignore { get; } = new IgnoreFileHandle();
	private readonly MockFileSystem _fileSystem;
	private readonly Action<FileHandle> _releaseCallback;

	public FileHandle(MockFileSystem fileSystem, object accessKey,
		Action<FileHandle> releaseCallback,
		FileAccess access,
		FileShare share, bool deleteAccess)
	{
		_fileSystem = fileSystem;
		AccessKey = accessKey;
		_releaseCallback = releaseCallback;
		Access = access;
		DeleteAccess = deleteAccess;
		if (_fileSystem.Execute.IsWindows)
		{
			Share = share;
		}
		else
		{
			Share = share == FileShare.None
				? FileShare.None
				: FileShare.ReadWrite;
		}
	}

	/// <summary>
	///     The key under which the handles of the file are registered.
	/// </summary>
	public object AccessKey { get; }

	/// <summary>
	///     Whether the handle is still registered, so that disposing it twice releases it only once.
	/// </summary>
	public bool IsRegistered { get; set; }

	/// <summary>
	///     The next open handle of the same file, so that registering a handle needs no collection per file.
	/// </summary>
	public FileHandle? Next { get; set; }

	/// <summary>
	///     The previous open handle of the same file, so that releasing a handle needs no search.
	/// </summary>
	public FileHandle? Previous { get; set; }

	#region IStorageAccessHandle Members

	/// <inheritdoc cref="IStorageAccessHandle.Access" />
	public FileAccess Access { get; }

	/// <inheritdoc cref="IStorageAccessHandle.DeleteAccess" />
	public bool DeleteAccess { get; }

	/// <inheritdoc cref="IStorageAccessHandle.Share" />
	public FileShare Share { get; }

	/// <inheritdoc cref="IDisposable.Dispose()" />
	public void Dispose()
	{
		_releaseCallback.Invoke(this);
	}

	#endregion

	public bool GrantAccess(
		FileAccess access,
		FileShare share,
		bool deleteAccess,
		bool ignoreFileShare)
	{
		FileShare usedShare = share;
		FileShare currentShare = Share;
		if (!_fileSystem.Execute.IsWindows)
		{
			usedShare = FileShare.ReadWrite;
			if (ignoreFileShare)
			{
				currentShare = FileShare.ReadWrite;
			}
		}

		if (deleteAccess)
		{
			// `FileShare` is a flags enum: a file opened with `FileShare.Delete` combined with read or write
			// sharing still permits deletion.
			return !_fileSystem.Execute.IsWindows || Share.HasFlag(FileShare.Delete);
		}

		// On Unix, .NET takes an exclusive `flock` for `FileShare.None` and a shared one otherwise, so an exclusive
		// request conflicts with every open handle.
		if (!_fileSystem.Execute.IsWindows && !ignoreFileShare && share == FileShare.None)
		{
			return false;
		}

		return CheckAccessWithShare(access, currentShare) &&
		       CheckAccessWithShare(Access, usedShare);
	}

	/// <inheritdoc cref="object.ToString()" />
	public override string ToString()
		=> $"{(DeleteAccess ? "Delete" : Access)} | {Share}";

	private static bool CheckAccessWithShare(FileAccess access, FileShare share)
	{
		switch (access)
		{
			case FileAccess.Read:
				return share.HasFlag(FileShare.Read);
			case FileAccess.Write:
				return share.HasFlag(FileShare.Write);
			default:
				return share.HasFlag(FileShare.ReadWrite);
		}
	}

	private sealed class IgnoreFileHandle : IStorageAccessHandle
	{
		#region IStorageAccessHandle Members

		/// <inheritdoc cref="IStorageAccessHandle.Access" />
		public FileAccess Access
			=> FileAccess.ReadWrite;

		/// <inheritdoc cref="IStorageAccessHandle.DeleteAccess" />
		public bool DeleteAccess
			=> false;

		/// <inheritdoc cref="IStorageAccessHandle.Share" />
		public FileShare Share
			=> FileShare.ReadWrite;

		/// <inheritdoc cref="IDisposable.Dispose()" />
		public void Dispose()
		{
			// Do nothing
		}

		#endregion
	}
}
