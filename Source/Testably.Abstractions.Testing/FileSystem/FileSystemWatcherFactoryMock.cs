using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.FileSystem;

internal sealed class FileSystemWatcherFactoryMock
	: IFileSystemWatcherFactory
{
	private readonly MockFileSystem _fileSystem;

	internal FileSystemWatcherFactoryMock(MockFileSystem fileSystem)
	{
		_fileSystem = fileSystem;
	}

	#region IFileSystemWatcherFactory Members

	/// <inheritdoc cref="IFileSystemEntity.FileSystem" />
	public IFileSystem FileSystem
		=> _fileSystem;

	/// <inheritdoc cref="IFileSystemWatcherFactory.New()" />
	public IFileSystemWatcher New()
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileSystemWatcher.RegisterMethod(nameof(New));

		return CreateWatcher();
	}

	/// <inheritdoc cref="IFileSystemWatcherFactory.New(string)" />
	public IFileSystemWatcher New(string path)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileSystemWatcher.RegisterMethod(nameof(New),
				path);

		path = path.EnsureValidArgument(_fileSystem);
		if (_fileSystem.Execute.IsWindows)
		{
			return new WindowsFileSystemWatcherMock(_fileSystem, path);
		}

		if (_fileSystem.Execute.IsMac)
		{
			return new MacFileSystemWatcherMock(_fileSystem, path);
		}

		return new LinuxFileSystemWatcherMock(_fileSystem, path);
	}

	/// <inheritdoc cref="IFileSystemWatcherFactory.New(string, string)" />
	public IFileSystemWatcher New(string path, string filter)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileSystemWatcher.RegisterMethod(nameof(New),
				path, filter);

		path = path.EnsureValidArgument(_fileSystem);
		if (_fileSystem.Execute.IsWindows)
		{
			return new WindowsFileSystemWatcherMock(_fileSystem, path, filter);
		}

		if (_fileSystem.Execute.IsMac)
		{
			return new MacFileSystemWatcherMock(_fileSystem, path, filter);
		}

		return new LinuxFileSystemWatcherMock(_fileSystem, path, filter);
	}

	/// <inheritdoc cref="IFileSystemWatcherFactory.Wrap(FileSystemWatcher)" />
	[return: NotNullIfNotNull("fileSystemWatcher")]
	// ReSharper disable once ReturnTypeCanBeNotNullable
	public IFileSystemWatcher? Wrap(FileSystemWatcher? fileSystemWatcher)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileSystemWatcher.RegisterMethod(nameof(Wrap),
				fileSystemWatcher);

		if (fileSystemWatcher == null)
		{
			return null;
		}

		FileSystemWatcherMockBase fileSystemWatcherMock = CreateWatcher();
		fileSystemWatcherMock.Path = fileSystemWatcher.Path;
#if FEATURE_FILESYSTEMWATCHER_ADVANCED
		foreach (string filter in fileSystemWatcher.Filters)
		{
			fileSystemWatcherMock.Filters.Add(filter);
		}
#else
		fileSystemWatcherMock.Filter = fileSystemWatcher.Filter;
#endif
		fileSystemWatcherMock.NotifyFilter = fileSystemWatcher.NotifyFilter;
		fileSystemWatcherMock.IncludeSubdirectories =
			fileSystemWatcher.IncludeSubdirectories;
		fileSystemWatcherMock.InternalBufferSize =
			fileSystemWatcher.InternalBufferSize;
		fileSystemWatcherMock.EnableRaisingEvents =
			fileSystemWatcher.EnableRaisingEvents;
		return fileSystemWatcherMock;
	}

	#endregion

	private FileSystemWatcherMockBase CreateWatcher()
	{
		if (_fileSystem.Execute.IsWindows)
		{
			return new WindowsFileSystemWatcherMock(_fileSystem);
		}

		if (_fileSystem.Execute.IsMac)
		{
			return new MacFileSystemWatcherMock(_fileSystem);
		}

		return new LinuxFileSystemWatcherMock(_fileSystem);
	}
}
