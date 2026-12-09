// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
//
// Modified by Testably: adapted from System.IO.FileSystemWatcher in dotnet/runtime
// (src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemWatcher.cs)
// to watch the MockFileSystem instead of the real file system.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Enumeration;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.Testing.Statistics;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Mocked instance of a <see cref="IFileSystemWatcher" />, with one subclass per platform.
/// </summary>
/// <remarks>
///     For more information about the implementation, see
///     <see href="https://github.com/Testably/Testably.Abstractions/blob/main/Docs/FileSystemWatcherMock.md">_/Docs/FileSystemWatcherMock.md</see>
/// </remarks>
/// <devdoc>
///     Listens to the system directory change notifications and
///     raises events when a directory or file within a directory changes.
/// </devdoc>
internal abstract class FileSystemWatcherMockBase : Component, ISupportInitialize, IFileSystemWatcher
{
	// The watch filter for the API call.
	private const NotifyFilters DEFAULT_NOTIFY_FILTERS
		= NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName;

#if NETFRAMEWORK
	private const string DEFAULT_FILTER = "*.*";
#else
	private const string DEFAULT_FILTER = "*";
#endif

	private const int NOTIFY_FILTERS_VALID_MASK = (int)(NotifyFilters.Attributes
	                                                   | NotifyFilters.CreationTime
	                                                   | NotifyFilters.DirectoryName
	                                                   | NotifyFilters.FileName
	                                                   | NotifyFilters.LastAccess
	                                                   | NotifyFilters.LastWrite
	                                                   | NotifyFilters.Security
	                                                   | NotifyFilters.Size);

#if NET9_0_OR_GREATER
	protected readonly Lock _cancellationLock = new();
#else
	protected readonly object _cancellationLock = new();
#endif
	private CancellationTokenSource? _cancellationTokenSource;
	protected IDisposable? _changeHandler;

	// Directory being monitored
	protected string _directory;

	// Used for synchronization
	private bool _disposed;

	// Flag to note whether we are attached to the thread pool and responding to changes
	protected bool _enabled;

	protected readonly MockFileSystem _fileSystem;

	// Filters collection
	private readonly NormalizedFilterCollection _filters;

	// Flag to watch subtree of this directory
	protected bool _includeSubdirectories;

	// Are we in init?
	private bool _initializing;

	// Buffer size
	protected uint _internalBufferSize = 8192;

	// The watcher reads these instead of the public properties, so that delivering events registers no property
	// access in the statistics.
	protected NotifyFilters _notifyFilters = DEFAULT_NOTIFY_FILTERS;
	private ISynchronizeInvoke? _synchronizingObject;

	// Event handlers
	private FileSystemEventHandler? _onChangedHandler;
	private FileSystemEventHandler? _onCreatedHandler;
	private FileSystemEventHandler? _onDeletedHandler;
	private ErrorEventHandler? _onErrorHandler;
	private RenamedEventHandler? _onRenamedHandler;

	/// <devdoc>
	///     Initializes a new instance of the <see cref='System.IO.FileSystemWatcher' /> class.
	/// </devdoc>
	private protected FileSystemWatcherMockBase(MockFileSystem fileSystem)
	{
		_fileSystem = fileSystem;
		_filters = new NormalizedFilterCollection();
		_directory = string.Empty;
	}

	/// <devdoc>
	///     Initializes a new instance of the <see cref='System.IO.FileSystemWatcher' /> class,
	///     given the specified directory to monitor.
	/// </devdoc>
	private protected FileSystemWatcherMockBase(MockFileSystem fileSystem, string path) : this(fileSystem)
	{
		CheckPathValidity(path);
		_directory = path;
	}

	/// <devdoc>
	///     Initializes a new instance of the <see cref='System.IO.FileSystemWatcher' /> class,
	///     given the specified directory and type of files to monitor.
	/// </devdoc>
	private protected FileSystemWatcherMockBase(MockFileSystem fileSystem, string path, string filter) : this(fileSystem, path)
	{
		Filter = filter ?? throw new ArgumentNullException(nameof(filter));
	}

	/// <inheritdoc cref="IFileSystemEntity.FileSystem" />
	public IFileSystem FileSystem => _fileSystem;

	/// <inheritdoc cref="IFileSystemWatcher.EnableRaisingEvents" />
	public bool EnableRaisingEvents
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(EnableRaisingEvents), PropertyAccess.Get);

			return _enabled;
		}
		set
		{
			using IDisposable registration = RegisterProperty(nameof(EnableRaisingEvents), PropertyAccess.Set);

			if (_enabled == value)
			{
				return;
			}

			if (IsSuspended())
			{
				_enabled = value; // Alert the Component to start watching for events when EndInit is called.
			}
			else
			{
				if (value)
				{
					StartRaisingEventsIfNotDisposed(); // will set _enabled to true once successfully started
				}
				else
				{
					StopRaisingEvents(); // will set _enabled to false
				}
			}
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.Filter" />
	public string Filter
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(Filter), PropertyAccess.Get);

			return Filters.Count == 0 ? DEFAULT_FILTER : Filters[0];
		}
		set
		{
			using IDisposable registration = RegisterProperty(nameof(Filter), PropertyAccess.Set);

			Filters.Clear();
			Filters.Add(value);
		}
	}

#if FEATURE_FILESYSTEMWATCHER_ADVANCED
	/// <inheritdoc cref="IFileSystemWatcher.Filters" />
#endif
	public Collection<string> Filters
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(Filters), PropertyAccess.Get);

			return _filters;
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.IncludeSubdirectories" />
	public bool IncludeSubdirectories
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(IncludeSubdirectories), PropertyAccess.Get);

			return _includeSubdirectories;
		}
		set
		{
			using IDisposable registration = RegisterProperty(nameof(IncludeSubdirectories), PropertyAccess.Set);

			if (_includeSubdirectories == value)
			{
				return;
			}

			_includeSubdirectories = value;

			Restart();
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.InternalBufferSize" />
	public int InternalBufferSize
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(InternalBufferSize), PropertyAccess.Get);

			return (int)_internalBufferSize;
		}
		set
		{
			using IDisposable registration = RegisterProperty(nameof(InternalBufferSize), PropertyAccess.Set);

			if (_internalBufferSize == value)
			{
				return;
			}

			if (value < 4096)
			{
				_internalBufferSize = 4096;
			}
			else
			{
				_internalBufferSize = (uint)value;
			}

			Restart();
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.NotifyFilter" />
	public NotifyFilters NotifyFilter
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(NotifyFilter), PropertyAccess.Get);

			return _notifyFilters;
		}
		set
		{
			using IDisposable registration = RegisterProperty(nameof(NotifyFilter), PropertyAccess.Set);

			if (((int)value & ~NOTIFY_FILTERS_VALID_MASK) != 0)
			{
				throw ExceptionFactory.InvalidEnumArgument(
					_fileSystem.Execute, nameof(value), (int)value, typeof(NotifyFilters)
				);
			}

			if (_notifyFilters == value)
			{
				return;
			}

			_notifyFilters = value;

			Restart();
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.Path" />
	[Editor(
		"System.Diagnostics.Design.FSWPathEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a",
		"System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
	)]
	public string Path
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(Path), PropertyAccess.Get);

			return _directory;
		}
		set
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileSystemWatcher.RegisterPathProperty(value, nameof(Path), PropertyAccess.Set);

			// ReSharper disable once ConstantNullCoalescingCondition
			value ??= string.Empty;

			if (string.Equals(_directory, value, _fileSystem.Execute.StringComparisonMode))
			{
				return;
			}

			if (value.Length == 0)
			{
				throw ExceptionFactory.DirectoryNameIsInvalid(value, nameof(Path));
			}

			if (!IsWatchableDirectory(value))
			{
				throw ExceptionFactory.DirectoryNameDoesNotExist(value, nameof(Path));
			}

			_directory = value;
			Restart();
		}
	}

	/// <inheritdoc cref="Component.Site" />
	public override ISite? Site
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(Site), PropertyAccess.Get);

			return base.Site;
		}
		set
		{
			using IDisposable registration = RegisterProperty(nameof(Site), PropertyAccess.Set);

			base.Site = value;

			// set EnableRaisingEvents to true at design time so the user
			// doesn't have to manually.
			if (Site is { DesignMode: true })
			{
				EnableRaisingEvents = true;
			}
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.SynchronizingObject" />
	public ISynchronizeInvoke? SynchronizingObject
	{
		get
		{
			using IDisposable registration = RegisterProperty(nameof(SynchronizingObject), PropertyAccess.Get);

			return _synchronizingObject;
		}
		set
		{
			using IDisposable registration = RegisterProperty(nameof(SynchronizingObject), PropertyAccess.Set);

			_synchronizingObject = value;
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.Changed" />
	public event FileSystemEventHandler? Changed
	{
		add => _onChangedHandler += value;
		remove => _onChangedHandler -= value;
	}

	/// <inheritdoc cref="IFileSystemWatcher.Created" />
	public event FileSystemEventHandler? Created
	{
		add => _onCreatedHandler += value;
		remove => _onCreatedHandler -= value;
	}

	/// <inheritdoc cref="IFileSystemWatcher.Deleted" />
	public event FileSystemEventHandler? Deleted
	{
		add => _onDeletedHandler += value;
		remove => _onDeletedHandler -= value;
	}

	/// <inheritdoc cref="IFileSystemWatcher.Error" />
	public event ErrorEventHandler? Error
	{
		add => _onErrorHandler += value;
		remove => _onErrorHandler -= value;
	}

	/// <inheritdoc cref="IFileSystemWatcher.Renamed" />
	public event RenamedEventHandler? Renamed
	{
		add => _onRenamedHandler += value;
		remove => _onRenamedHandler -= value;
	}

	/// <inheritdoc cref="IFileSystemWatcher.BeginInit()" />
	public void BeginInit()
	{
		using IDisposable registration = RegisterMethod(nameof(BeginInit));

		bool oldEnabled = _enabled;
		StopRaisingEvents();
		_enabled = oldEnabled;
		_initializing = true;
	}

	/// <inheritdoc cref="IFileSystemWatcher.EndInit()" />
	public void EndInit()
	{
		using IDisposable registration = RegisterMethod(nameof(EndInit));

		_initializing = false;

		// Start listening to events if _enabled was set to true at some point.
		if (_directory.Length != 0 && _enabled)
		{
			// Only .NET Framework checks whether the watcher was disposed when EndInit starts it.
			if (_fileSystem.Execute.IsNetFramework)
			{
				StartRaisingEventsIfNotDisposed();
			}
			else
			{
				StartRaisingEvents();
			}
		}
	}

	/// <inheritdoc cref="IFileSystemWatcher.WaitForChanged(WatcherChangeTypes)" />
	public IWaitForChangedResult WaitForChanged(WatcherChangeTypes changeType)
	{
		using IDisposable registration = RegisterMethod(nameof(WaitForChanged), changeType);

		return WaitForChanged(changeType, Timeout.Infinite);
	}

	/// <inheritdoc cref="IFileSystemWatcher.WaitForChanged(WatcherChangeTypes, int)" />
	public virtual IWaitForChangedResult WaitForChanged(WatcherChangeTypes changeType, int timeout)
	{
		using IDisposable registration = RegisterMethod(nameof(WaitForChanged), changeType, timeout);

		// The full framework implementation doesn't do any argument validation, so
		// none is done here, either.

		TaskCompletionSource<IWaitForChangedResult> tcs = new();
		FileSystemEventHandler? fseh = AddWaitForChangedHandler(changeType, tcs);
		RenamedEventHandler? reh = AddWaitForRenamedHandler(changeType, tcs);

		try
		{
			// Enable the FSW if it wasn't already.
			bool wasEnabled = EnableRaisingEvents;

			if (!wasEnabled)
			{
				EnableRaisingEvents = true;
			}

			// Block until an appropriate event arrives or until we timeout.
			Debug.Assert(EnableRaisingEvents, "Expected EnableRaisingEvents to be true");
			tcs.Task.Wait(timeout, CancellationToken.None);

			// Reset the enabled state to what it was.
			EnableRaisingEvents = wasEnabled;
		}
		finally
		{
			RemoveWaitForChangedHandlers(changeType, fseh, reh);
		}

		// Return the results.
		return tcs.Task.Status == TaskStatus.RanToCompletion
			? tcs.Task.Result
			: WaitForChangedResultMock.TimedOutResult;
	}

#if FEATURE_FILESYSTEM_NET_7_OR_GREATER
	/// <inheritdoc cref="IFileSystemWatcher.WaitForChanged(WatcherChangeTypes, TimeSpan)" />
	public IWaitForChangedResult WaitForChanged(WatcherChangeTypes changeType, TimeSpan timeout)
	{
		using IDisposable registration = RegisterMethod(nameof(WaitForChanged), changeType, timeout);

		return WaitForChanged(changeType, ToTimeoutMilliseconds(timeout));
	}
#endif

	/// <summary>
	///     Registers the handler for the <see cref="WaitForChanged(WatcherChangeTypes, int)" /> result based on what
	///     events are desired. The full framework doesn't register for the Error event, so this doesn't either.
	/// </summary>
	private FileSystemEventHandler? AddWaitForChangedHandler(WatcherChangeTypes changeType,
		TaskCompletionSource<IWaitForChangedResult> tcs)
	{
		if ((changeType
		     & (WatcherChangeTypes.Created
		        | WatcherChangeTypes.Deleted
		        | WatcherChangeTypes.Changed))
		    == 0)
		{
			return null;
		}

		FileSystemEventHandler fseh = (_, e) =>
		{
			if ((e.ChangeType & changeType) != 0)
			{
				tcs.TrySetResult(
					new WaitForChangedResultMock(
						e.ChangeType, e.Name, oldName: null, timedOut: false
					)
				);
			}
		};

		if (changeType.HasFlag(WatcherChangeTypes.Created))
		{
			Created += fseh;
		}

		if (changeType.HasFlag(WatcherChangeTypes.Deleted))
		{
			Deleted += fseh;
		}

		if (changeType.HasFlag(WatcherChangeTypes.Changed))
		{
			Changed += fseh;
		}

		return fseh;
	}

	private RenamedEventHandler? AddWaitForRenamedHandler(WatcherChangeTypes changeType,
		TaskCompletionSource<IWaitForChangedResult> tcs)
	{
		if (!changeType.HasFlag(WatcherChangeTypes.Renamed))
		{
			return null;
		}

		RenamedEventHandler reh = (_, e) =>
		{
			if ((e.ChangeType & changeType) != 0)
			{
				tcs.TrySetResult(
					new WaitForChangedResultMock(e.ChangeType, e.Name, e.OldName, timedOut: false)
				);
			}
		};

		Renamed += reh;
		return reh;
	}

	private void RemoveWaitForChangedHandlers(WatcherChangeTypes changeType, FileSystemEventHandler? fseh,
		RenamedEventHandler? reh)
	{
		if (reh != null)
		{
			Renamed -= reh;
		}

		if (fseh == null)
		{
			return;
		}

		if (changeType.HasFlag(WatcherChangeTypes.Changed))
		{
			Changed -= fseh;
		}

		if (changeType.HasFlag(WatcherChangeTypes.Deleted))
		{
			Deleted -= fseh;
		}

		if (changeType.HasFlag(WatcherChangeTypes.Created))
		{
			Created -= fseh;
		}
	}

	private void CheckPathValidity(string path)
	{
		if (path == null)
		{
			throw new ArgumentNullException(nameof(path));
		}

		// Early check for directory parameter so that an exception can be thrown as early as possible.
		if (path.Length == 0)
		{
			throw ExceptionFactory.DirectoryNameIsInvalid(path, nameof(path));
		}

		if (!IsWatchableDirectory(path))
		{
			throw ExceptionFactory.DirectoryNameDoesNotExist(path, nameof(path));
		}
	}

	/// <inheritdoc cref="Component.Dispose(bool)" />
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				//Stop raising events cleans up managed and
				//unmanaged resources.
				// .NET Framework keeps the enabled flag of a disposed watcher, which can never be running again.
				if (!_fileSystem.Execute.IsNetFramework || !_disposed || IsSuspended())
				{
					StopRaisingEvents();
				}

				// Clean up managed resources
				_onChangedHandler = null;
				_onCreatedHandler = null;
				_onDeletedHandler = null;
				_onRenamedHandler = null;
				_onErrorHandler = null;
			}
		}
		finally
		{
			_disposed = true;
			base.Dispose(disposing);
		}
	}

	private FileSystemEventHandler? GetHandler(WatcherChangeTypes changeType)
	{
		switch (changeType)
		{
			case WatcherChangeTypes.Created:
				return _onCreatedHandler;

			case WatcherChangeTypes.Deleted:
				return _onDeletedHandler;

			case WatcherChangeTypes.Changed:
				return _onChangedHandler;
		}

		Debug.Fail("Unknown FileSystemEvent change type!  Value: " + changeType);

		return null;
	}

	private void InvokeOn(FileSystemEventArgs e, FileSystemEventHandler? handler)
	{
		if (handler == null)
		{
			return;
		}

		ISynchronizeInvoke? syncObj = _synchronizingObject;

		if (syncObj is { InvokeRequired: true })
		{
			syncObj.BeginInvoke(
				handler, [
					this, e,
				]
			);
		}
		else
		{
			handler(this, e);
		}
	}

	private bool IsSuspended()
		=> _initializing || DesignMode;

	/// <summary>
	///     Sees if the name given matches the name filter we have.
	/// </summary>
	private bool MatchPattern(ReadOnlySpan<char> relativePath)
	{
		string name = _fileSystem.Execute.Path.GetFileName(relativePath.ToString());

		if (string.IsNullOrEmpty(name))
		{
			return false;
		}

		string[] filters = _filters.GetFilters();

		if (filters.Length == 0)
		{
			return true;
		}

		foreach (string filter in filters)
		{
			if (MatchesFilter(filter, name))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	///     Raises the event to each handler in the list.
	/// </summary>
	private void NotifyFileSystemEventArgs(WatcherChangeTypes changeType, string name)
	{
		FileSystemEventHandler? handler = GetHandler(changeType);

		if (handler != null && MatchPattern(string.IsNullOrEmpty(name) ? _directory : name))
		{
			FileSystemEventArgs args = new(changeType, _directory, name);
			SetFileSystemEventArgsFullPath(args);
			InvokeOn(args, handler);
		}
	}

	/// <summary>
	///     Raises the event to each handler in the list.
	/// </summary>
	protected void NotifyInternalBufferOverflowEvent()
	{
		if (_onErrorHandler != null)
		{
			OnError(new ErrorEventArgs(ExceptionFactory.TooManyChangesAtOnce(_directory)));
		}
	}

	/// <summary>
	///     Raises the event to each handler in the list.
	/// </summary>
	private void NotifyRenameEventArgs(
		WatcherChangeTypes action,
		ReadOnlySpan<char> name,
		ReadOnlySpan<char> oldName
	)
	{
		// filter if there's no handler or neither new name or old name match a specified pattern
		if (_onRenamedHandler != null && (MatchPattern(name) || MatchPattern(oldName)))
		{
			RenamedEventArgs args = new(
				action, _directory, name.IsEmpty ? null : name.ToString(),
				oldName.IsEmpty ? null : oldName.ToString()
			);
			SetFileSystemEventArgsFullPath(args);
			SetRenamedEventArgsFullPath(args);
			OnRenamed(args);
		}
	}

	/// <devdoc>
	///     Raises the <see cref='System.IO.FileSystemWatcher.Error' /> event.
	/// </devdoc>
	protected void OnError(ErrorEventArgs e)
	{
		ErrorEventHandler? handler = _onErrorHandler;

		if (handler == null)
		{
			return;
		}

		ISynchronizeInvoke? syncObj = _synchronizingObject;

		if (syncObj is { InvokeRequired: true })
		{
			syncObj.BeginInvoke(
				handler, [
					this, e,
				]
			);
		}
		else
		{
			handler(this, e);
		}
	}

	/// <devdoc>
	///     Raises the <see cref='System.IO.FileSystemWatcher.Renamed' /> event.
	/// </devdoc>
	private void OnRenamed(RenamedEventArgs e)
	{
		RenamedEventHandler? handler = _onRenamedHandler;

		if (handler == null)
		{
			return;
		}

		ISynchronizeInvoke? syncObj = _synchronizingObject;

		if (syncObj is { InvokeRequired: true })
		{
			syncObj.BeginInvoke(
				handler, [
					this, e,
				]
			);
		}
		else
		{
			handler(this, e);
		}
	}

	/// <devdoc>
	///     Stops and starts this object.
	/// </devdoc>
	/// <internalonly />
	protected void Restart()
	{
		if (!IsSuspended() && _enabled)
		{
			StopRaisingEvents();
			StartRaisingEventsIfNotDisposed();
		}
	}

	private void StartRaisingEventsIfNotDisposed()
	{
		//Cannot allocate the directoryHandle and the readBuffer if the object has been disposed; finalization has been suppressed.
		if (_disposed)
		{
			if (_fileSystem.Execute.IsNetFramework)
			{
				// .NET Framework sets the enabled flag before it fails to start.
				_enabled = true;
			}

			throw ExceptionFactory.ObjectDisposed(this);
		}

		StartRaisingEvents();
	}

	protected void StopRaisingEvents()
	{
		_enabled = false;

		if (IsSuspended())
		{
			return;
		}

		lock (_cancellationLock)
		{
			if (_cancellationTokenSource?.IsCancellationRequested == false)
			{
				_cancellationTokenSource.Cancel();
			}
		}

		_changeHandler?.Dispose();
		_changeHandler = null;
	}

	/// <summary>
	///     Moves the watched directory of the <paramref name="session" /> to <paramref name="movedLocation" />. For a
	///     symbolic link, the real watcher holds the target, so the target moved, while changes are still reported
	///     below the link.
	/// </summary>
	protected static void FollowWatchedDirectory(Session session, string movedLocation)
	{
		if (session.LinkTarget != null)
		{
			session.LinkTarget = movedLocation;
		}
		else
		{
			session.WatchedLocation = movedLocation;
		}
	}

	/// <summary>
	///     Checks whether the change renames a parent directory of the watched <paramref name="location" />.
	/// </summary>
	protected bool TryGetLocationAfterParentMove(ChangeDescription changeDescription, string location,
		[NotNullWhen(true)] out string? movedLocation)
	{
		movedLocation = null;
		if (changeDescription.ChangeType != WatcherChangeTypes.Renamed || changeDescription.OldPath == null)
		{
			return false;
		}

		string oldParent = GetNormalizedFullPath(changeDescription.OldPath);
		if (location.Length <= oldParent.Length + 1
		    || location[oldParent.Length] != _fileSystem.Execute.Path.DirectorySeparatorChar
		    || !location.StartsWith(oldParent, _fileSystem.Execute.StringComparisonMode))
		{
			return false;
		}

		movedLocation = GetNormalizedFullPath(changeDescription.Path) + location[oldParent.Length..];
		return true;
	}

	/// <summary>
	///     The storage moves a directory by first moving each child into the not yet existing destination, but the
	///     operating system only reports the rename of the directory itself.
	/// </summary>
	protected bool IsMovedWithAncestor(ChangeDescription changeDescription)
		=> changeDescription.ChangeType == WatcherChangeTypes.Renamed
		   && _fileSystem.Execute.Path.GetDirectoryName(changeDescription.Path) is { Length: > 0 } parent
		   && !_fileSystem.Directory.Exists(parent);

	protected bool IsSameOrBelow(string normalizedPath, string location)
		=> normalizedPath.StartsWith(location, _fileSystem.Execute.StringComparisonMode)
		   && (normalizedPath.Length == location.Length
		       || normalizedPath[location.Length] == _fileSystem.Execute.Path.DirectorySeparatorChar);

	protected bool IsWatchedDirectory(string? path, string location)
		=> path != null
		   && string.Equals(GetNormalizedFullPath(path), location, _fileSystem.Execute.StringComparisonMode);

	protected bool IsWatchedDirectoryRemoval(ChangeDescription changeDescription, string location)
		=> changeDescription.ChangeType switch
		{
			WatcherChangeTypes.Deleted => IsWatchedDirectory(changeDescription.Path, location),
			WatcherChangeTypes.Renamed => IsWatchedDirectory(changeDescription.OldPath, location),
			_ => false,
		};

	/// <summary>
	///     Reports a swallowed handler exception, so that a test that stops receiving events can see why.
	/// </summary>
	/// <remarks>
	///     <see cref="Debug" /> is compiled out of the released package, but <see cref="Trace" /> is not.
	/// </remarks>
	protected void TraceIgnoredHandlerException(string handler, Exception exception)
		=> Trace.WriteLine(
			$"The mocked FileSystemWatcher for '{_directory}' stopped watching, because {handler} threw: {exception}",
			"Testably.Abstractions.Testing");

	/// <summary>
	///     Stops only the session that owns <paramref name="changeHandler" />: the user may already have started a new
	///     one, e.g. from the <see cref="Error" /> handler.
	/// </summary>
	protected void StopSession(IDisposable changeHandler, CancellationTokenSource cancellationTokenSource)
	{
		Interlocked.CompareExchange(ref _changeHandler, null, changeHandler);
		changeHandler.Dispose();

		lock (_cancellationLock)
		{
			if (!cancellationTokenSource.IsCancellationRequested)
			{
				cancellationTokenSource.Cancel();
			}
		}
	}

	protected static void CheckRenamePremise(RenamedContext context)
	{
		Debug.Assert(
			context is not { ComesFromOutside: true, GoesToInside: true },
			"The premise { ComesFromOutside: true, GoesToInside: true } should have been handled."
		);

		Debug.Assert(
			context is not { ComesFromInside: true, GoesToInside: true },
			"The premise { ComesFromInside: true, GoesToInside: true } should have been handled."
		);

		Debug.Assert(!context.GoesToOutside, "The premise { GoesToOutside: true } should have been handled.");

		Debug.Assert(!context.ComesFromOutside, "The premise { ComesFromOutside: true } should have been handled.");
	}

	protected void FireCreated(Session session, ChangeDescription item)
	{
		if (!session.IsStopped)
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Created, GetRelativeName(session, item.Path));
		}
	}

	protected void FireDeleted(Session session, ChangeDescription item)
	{
		if (!session.IsStopped)
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Deleted, GetRelativeName(session, item.OldPath!));
		}
	}

	protected void FireRenamed(Session session, ChangeDescription item)
	{
		if (item.OldPath == null || session.IsStopped)
		{
			return;
		}

		NotifyRenameEventArgs(
			WatcherChangeTypes.Renamed, GetRelativeName(session, item.Path).AsSpan(),
			GetRelativeName(session, item.OldPath).AsSpan()
		);
	}

	protected string GetNormalizedFullPath(string path)
	{
		string normalized = _fileSystem.Execute.Path.GetFullPath(path);

		return normalized.TrimEnd(_fileSystem.Execute.Path.DirectorySeparatorChar);
	}

	/// <summary>
	///     Follows the symbolic links of <paramref name="path" /> to the final target.
	/// </summary>
	/// <returns>
	///     <see langword="false" />, when the final target is no existing directory, e.g. because a link points to a
	///     file, to a missing entry or to itself.
	/// </returns>
	protected bool TryResolveLinks(string path, [NotNullWhen(true)] out IStorageLocation? target)
	{
		// The number of links Linux follows before it reports a loop (MAXSYMLINKS).
		const int maxLinksToFollow = 40;
		IStorageLocation location = _fileSystem.Storage.GetLocation(path);
		IStorageContainer container = _fileSystem.Storage.GetContainer(location);
		for (int i = 0; container.LinkTarget != null; i++)
		{
			if (i == maxLinksToFollow)
			{
				target = null;
				return false;
			}

			string linkDirectory = location.GetParent()?.FullPath ?? string.Empty;
			location = _fileSystem.Storage.GetLocation(
				_fileSystem.Execute.Path.Combine(linkDirectory, container.LinkTarget));
			container = _fileSystem.Storage.GetContainer(location);
		}

		target = location;
		return container.Type == FileSystemTypes.Directory;
	}

	/// <summary>
	///     The real watcher watches the target of a symbolic link, but reports the paths below the watched link.
	/// </summary>
	protected ChangeDescription MapFromLinkTarget(ChangeDescription change, string? linkTarget, string link)
	{
		if (linkTarget == null)
		{
			return change;
		}

		string? path = MapPath(change.Path);
		string? oldPath = MapPath(change.OldPath);
		if (path == null && oldPath == null)
		{
			return change;
		}

		return new ChangeDescription(
			change.ChangeType, change.FileSystemType, change.NotifyFilters,
			_fileSystem.Storage.GetLocation(path ?? change.Path),
			_fileSystem.Storage.GetLocation(oldPath ?? change.OldPath)
		);

		string? MapPath(string? changedPath)
		{
			if (changedPath == null)
			{
				return null;
			}

			string normalized = GetNormalizedFullPath(changedPath);
			return IsSameOrBelow(normalized, linkTarget)
				? link + normalized[linkTarget.Length..]
				: null;
		}
	}

	private string? GetNormalizedParent(string? path)
	{
		if (path == null)
		{
			return null;
		}

		string normalized = GetNormalizedFullPath(path);

		return _fileSystem.Execute.Path.GetDirectoryName(normalized)
			?.TrimEnd(_fileSystem.Execute.Path.DirectorySeparatorChar);
	}

	private string GetRelativeName(Session session, string path)
		=> path[session.FullPath.Length..].TrimStart(_fileSystem.Execute.Path.DirectorySeparatorChar);

	/// <summary>
	///     Counts the number of directory separators inside the relative path to the watched directory.
	/// </summary>
	/// <remarks>Returns -1 if the path is outside the watched directory.</remarks>
	private int GetSubDirectoryCount(Session session, string path)
	{
		string normalizedPath = GetNormalizedFullPath(path);

		if (!IsSameOrBelow(normalizedPath, session.FullPath))
		{
			return -1;
		}

		return normalizedPath[session.FullPath.Length..]
			.TrimStart(_fileSystem.Execute.Path.DirectorySeparatorChar)
			.Count(c => c == _fileSystem.Execute.Path.DirectorySeparatorChar);
	}

	protected bool IsInWatchedPath(ChangeDescription changeDescription, string location)
		=> MatchesWatcherPath(changeDescription.Path, _includeSubdirectories, location)
		   || (changeDescription.ChangeType == WatcherChangeTypes.Renamed
		       && MatchesWatcherPath(changeDescription.OldPath, _includeSubdirectories, location));

	protected bool IsItemNameChange(ChangeDescription changeDescription)
	{
		string normalizedPath = GetNormalizedFullPath(changeDescription.Path);
		string normalizedOldPath = GetNormalizedFullPath(changeDescription.OldPath!);

		string name = _fileSystem.Execute.Path.GetFileName(normalizedPath);
		string oldName = _fileSystem.Execute.Path.GetFileName(normalizedOldPath);

		if (name.Equals(oldName, _fileSystem.Execute.StringComparisonMode))
		{
			return false;
		}

		if (name.Length == 0 || oldName.Length == 0)
		{
			return false;
		}

		string? parent = _fileSystem.Execute.Path.GetDirectoryName(normalizedPath);
		string? oldParent = _fileSystem.Execute.Path.GetDirectoryName(normalizedOldPath);

		return string.Equals(parent, oldParent, _fileSystem.Execute.StringComparisonMode);
	}

	protected bool MatchesWatcherPath(string? path, bool includeSubdirectories, string location)
	{
		if (path == null)
		{
			return false;
		}

		if (includeSubdirectories)
		{
			return IsSameOrBelow(GetNormalizedFullPath(path), location);
		}

		return string.Equals(GetNormalizedParent(path), location, _fileSystem.Execute.StringComparisonMode);
	}

	protected void NotifyChange(Session session, ChangeDescription item)
	{
		if (item.ChangeType.HasFlag(WatcherChangeTypes.Created))
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Created, GetRelativeName(session, item.Path));
		}

		if (item.ChangeType.HasFlag(WatcherChangeTypes.Deleted))
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Deleted, GetRelativeName(session, item.Path));
		}

		if (item.ChangeType.HasFlag(WatcherChangeTypes.Changed))
		{
			NotifyFileSystemEventArgs(WatcherChangeTypes.Changed, GetRelativeName(session, item.Path));
		}

		if (item.ChangeType.HasFlag(WatcherChangeTypes.Renamed))
		{
			TriggerRenameNotification(session, item);
		}

		if (MatchPattern(item.Path) || (item.OldPath != null && MatchPattern(item.OldPath)))
		{
			_fileSystem.ChangeHandler.NotifyWatcherTriggeredChange(item, this);
		}
	}

	private void SetFileSystemEventArgsFullPath(FileSystemEventArgs args)
	{
		if (_fileSystem.SimulationMode == SimulationMode.Native)
		{
			return;
		}

		string fullPath = _fileSystem.Execute.Path.Combine(_directory, args.Name ?? string.Empty);

		// FileSystemEventArgs combines the path with the separator of the host in
		// https://github.com/dotnet/runtime/blob/v8.0.4/src/libraries/System.IO.FileSystem.Watcher/src/System/IO/FileSystemEventArgs.cs
		// HACK: To simulate the separator of another OS, the private field must be overwritten using reflection!
		#pragma warning disable S3011 // The private field is the only way to simulate the path separator of another OS.
#if NETFRAMEWORK
		typeof(FileSystemEventArgs)
			.GetField("fullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, fullPath);
#else
		typeof(FileSystemEventArgs)
			.GetField("_fullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, fullPath);
#endif
		#pragma warning restore S3011
	}

	private void SetRenamedEventArgsFullPath(RenamedEventArgs args)
	{
		if (_fileSystem.SimulationMode == SimulationMode.Native)
		{
			return;
		}

		string oldFullPath = _fileSystem.Execute.Path.Combine(_directory, args.OldName ?? string.Empty);

		// See SetFileSystemEventArgsFullPath
		#pragma warning disable S3011 // The private field is the only way to simulate the path separator of another OS.
#if NETFRAMEWORK
		typeof(RenamedEventArgs)
			.GetField("oldFullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, oldFullPath);
#else
		typeof(RenamedEventArgs)
			.GetField("_oldFullPath", BindingFlags.Instance | BindingFlags.NonPublic)?
			.SetValue(args, oldFullPath);
#endif
		#pragma warning restore S3011
	}

#if FEATURE_FILESYSTEM_NET_7_OR_GREATER
	private static int ToTimeoutMilliseconds(TimeSpan timeout)
	{
		long totalMilliseconds = (long)timeout.TotalMilliseconds;
		if (totalMilliseconds < -1)
		{
			throw ExceptionFactory.TimerArgumentOutOfRange(nameof(timeout), totalMilliseconds);
		}

		ExceptionFactory.ThrowIfGreaterThan(totalMilliseconds, int.MaxValue, nameof(timeout));

		return (int)totalMilliseconds;
	}
#endif

	private void StartRaisingEvents()
	{
		if (IsSuspended())
		{
			_enabled = true;

			return;
		}

		if (_changeHandler != null)
		{
			return;
		}

		if (_directory.Length == 0)
		{
			FailToStartWithoutPath();

			return;
		}

		if (!_fileSystem.Directory.Exists(_directory)
		    || !TryResolveLinks(_directory, out IStorageLocation? watchedTarget))
		{
			FailToStartOnMissingDirectory();

			return;
		}

		CancellationTokenSource cancellationTokenSource = new();
		_cancellationTokenSource = cancellationTokenSource;

		StartRaisingEventsCore(watchedTarget, cancellationTokenSource);
	}

	/// <summary>
	///     Lets tests cancel the event delivery of the <paramref name="watcher" /> while it is running.
	/// </summary>
	internal static CancellationTokenSource? GetCancellationTokenSource(FileSystemWatcherMockBase watcher)
		=> watcher._cancellationTokenSource;

	/// <summary>
	///     Starts watching the <paramref name="watchedTarget" /> after <see cref="StartRaisingEvents" /> checked that
	///     the watcher can start.
	/// </summary>
	protected abstract void StartRaisingEventsCore(IStorageLocation watchedTarget,
		CancellationTokenSource cancellationTokenSource);

	/// <summary>
	///     The real watcher never watches anything without a path.
	/// </summary>
	protected abstract void FailToStartWithoutPath();

	/// <summary>
	///     The real watcher cannot watch a directory that was deleted after the path was set.
	/// </summary>
	protected abstract void FailToStartOnMissingDirectory();

#if NETFRAMEWORK
	private static bool MatchesFilter(string filter, string name)
		// .NET Framework matches with the Win32 rules, always ignores the case and lets "*" and "*.*" match every name.
		=> string.Equals(filter, "*", StringComparison.Ordinal)
		   || string.Equals(filter, "*.*", StringComparison.Ordinal)
		   || FileSystemName.MatchesWin32Expression(filter, name, ignoreCase: true);
#else
	private bool MatchesFilter(string filter, string name)
		=> FileSystemName.MatchesSimpleExpression(
			filter, name,
			ignoreCase: _fileSystem.Execute.StringComparisonMode == StringComparison.OrdinalIgnoreCase
		);
#endif

	protected abstract bool IsWatchableDirectory(string path);

	/// <summary>
	///     Raises the appropriate <see cref="Created" />, <see cref="Deleted" />, or <see cref="Renamed" /> events
	///     for a rename operation in the file system. Determines whether an item was moved into, out of,
	///     or within the watched directory, and raises the correct event(s) based on the platform and the current
	///     watcher settings (such as <see cref="IncludeSubdirectories" />).
	/// </summary>
	private void TriggerRenameNotification(Session session, ChangeDescription item)
	{
		bool comesFromOutside = !MatchesWatcherPath(item.OldPath, true, session.FullPath);
		bool goesToInside = MatchesWatcherPath(item.Path, false, session.FullPath);

		if (comesFromOutside && goesToInside)
		{
			FireCreated(session, item);

			return;
		}

		bool comesFromInside = MatchesWatcherPath(item.OldPath, false, session.FullPath);
		bool goesToOutside = !MatchesWatcherPath(item.Path, true, session.FullPath);

		if (goesToOutside && (comesFromInside || _includeSubdirectories))
		{
			FireDeleted(session, item);

			return;
		}

		if (comesFromInside && goesToInside)
		{
			FireRenamed(session, item);

			return;
		}

		if (comesFromOutside)
		{
			if (_includeSubdirectories)
			{
				FireCreated(session, item);
			}

			return;
		}

		RenamedContext context = new(
			comesFromOutside, comesFromInside, goesToInside, goesToOutside, GetSubDirectoryCount(session, item.OldPath!)
		);

		TriggerRenameNotificationCore(session, item, context);
	}

	/// <summary>
	///     Raises the events for a rename that <see cref="TriggerRenameNotification" /> leaves to the platform: a
	///     move between the watched directory and one of its subdirectories, or within the subdirectories.
	/// </summary>
	protected abstract void TriggerRenameNotificationCore(Session session, ChangeDescription item,
		RenamedContext context);

	protected IDisposable RegisterMethod(string name)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathMethod(_directory, name);

	protected IDisposable RegisterMethod<T1>(string name, T1 parameter1)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathMethod(_directory, name, parameter1);

	protected IDisposable RegisterMethod<T1, T2>(string name, T1 parameter1, T2 parameter2)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathMethod(
			_directory, name, parameter1, parameter2
		);

	private IDisposable RegisterProperty(string name, PropertyAccess access)
		=> _fileSystem.StatisticsRegistration.FileSystemWatcher.RegisterPathProperty(_directory, name, access);

	private sealed class NormalizedFilterCollection : Collection<string>
	{
		internal NormalizedFilterCollection() : base(new ImmutableStringList())
		{
		}

		internal string[] GetFilters() => ((ImmutableStringList)Items).Items;

		protected override void InsertItem(int index, string item)
			=> base.InsertItem(index, Normalize(item));

		protected override void SetItem(int index, string item)
			=> base.SetItem(index, Normalize(item));

		private static string Normalize(string item)
		{
#if NETFRAMEWORK
			return string.IsNullOrEmpty(item) ? DEFAULT_FILTER : item;
#else
			return string.IsNullOrEmpty(item)
			       || string.Equals(item, "*.*", StringComparison.Ordinal)
				? DEFAULT_FILTER
				: item;
#endif
		}

		/// <summary>
		///     List that maintains its underlying data in an immutable array, such that the list
		///     will never modify an array returned from its Items property. This is to allow
		///     the array to be enumerated safely while another thread might be concurrently mutating
		///     the collection.
		/// </summary>
		private sealed class ImmutableStringList : IList<string>
		{
			public string[] Items = [];

#region IList<string> Members

			public int Count => Items.Length;

			public bool IsReadOnly => false;

			public string this[int index]
			{
				get
				{
					string[] items = Items;

					ExceptionFactory.ThrowIfGreaterThanOrEqual(
						(uint)index, (uint)items.Length, nameof(index)
					);

					return items[index];
				}
				set
				{
					string[] clone = (string[])Items.Clone();
					clone[index] = value;
					Items = clone;
				}
			}

			public void Add(string item)
				// Collection<T> doesn't use this method.
				=> throw new NotSupportedException();

			public void Clear() => Items = [];

			public bool Contains(string item) => Array.IndexOf(Items, item) >= 0;

			public void CopyTo(string[] array, int arrayIndex) => Items.CopyTo(array, arrayIndex);

			public IEnumerator<string> GetEnumerator()
				=> ((IEnumerable<string>)Items).GetEnumerator();

			public int IndexOf(string item) => Array.IndexOf(Items, item);

			public void Insert(int index, string item)
			{
				string[] items = Items;
				string[] newItems = new string[items.Length + 1];
				items.AsSpan(0, index).CopyTo(newItems);
				items.AsSpan(index).CopyTo(newItems.AsSpan(index + 1));
				newItems[index] = item;
				Items = newItems;
			}

			public bool Remove(string item)
				// Collection<T> doesn't use this method.
				=> throw new NotSupportedException();

			public void RemoveAt(int index)
			{
				string[] items = Items;
				string[] newItems = new string[items.Length - 1];
				items.AsSpan(0, index).CopyTo(newItems);
				items.AsSpan(index + 1).CopyTo(newItems.AsSpan(index));
				Items = newItems;
			}

			IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

#endregion
		}
	}

	/// <summary>
	///     What the delivery reports next.
	/// </summary>
	protected enum NextDelivery
	{
		None,
		Change,
		Overflow,

		/// <summary>
		///     Only on Linux: a move out of the watched directory is held back, so the delivery waits for the next
		///     change before it reports the move.
		/// </summary>
		AwaitAfterMoveOut,
	}

	/// <summary>
	///     The state of one watching session, so that a read loop that is still delivering a change after a restart
	///     neither sees the paths of the next session nor raises further events.
	/// </summary>
	protected abstract class Session(string fullPath, CancellationToken token)
	{
		/// <summary>
		///     Windows drops the remaining events of a change, e.g. the <c>Created</c> after the <c>Deleted</c> of a
		///     move into a subdirectory, once the watcher was restarted or stopped during its delivery.
		/// </summary>
		public bool IsStopped => token.IsCancellationRequested;

		/// <summary>
		///     The location of the watched directory when the change that the read loop delivers was recorded.
		/// </summary>
		public string FullPath { get; set; } = fullPath;

		/// <summary>
		///     The current location of the watched directory, as the change callback sees it. Each queued change carries
		///     the location it was recorded under, because the moves that change it are not queued.
		/// </summary>
		public string WatchedLocation { get; set; } = fullPath;

		/// <summary>
		///     The current location of the target, when the watched directory is a symbolic link. The real watcher
		///     holds the target, so only moves of the target or its parents affect it, while the changes are reported
		///     below the link at <see cref="WatchedLocation" />.
		/// </summary>
		public string? LinkTarget { get; set; }

		/// <summary>
		///     Guards the state of the session and the buffer, so that concurrent changes see the state in the order of
		///     the buffer.
		/// </summary>
#if NET9_0_OR_GREATER
		public Lock SyncRoot { get; } = new();
#else
		public object SyncRoot { get; } = new();
#endif

		/// <summary>
		///     The buffer overflowed and the overflow was not delivered yet. Until then, the platform loses every
		///     further change.
		/// </summary>
		public bool Overflowed { get; set; }
	}

	protected readonly struct WaitForChangedResultMock(
		WatcherChangeTypes changeType,
		string? name,
		string? oldName,
		bool timedOut
	) : IWaitForChangedResult
	{
		/// <summary>
		///     The instance representing a timed out <see cref="WaitForChangedResult" />.
		/// </summary>
		public static readonly WaitForChangedResultMock TimedOutResult =
			new(changeType: 0, name: null, oldName: null, timedOut: true);

		/// <inheritdoc cref="IWaitForChangedResult.ChangeType" />
		public WatcherChangeTypes ChangeType { get; } = changeType;

		/// <inheritdoc cref="IWaitForChangedResult.Name" />
		public string? Name { get; } = name;

		/// <inheritdoc cref="IWaitForChangedResult.OldName" />
		public string? OldName { get; } = oldName;

		/// <inheritdoc cref="IWaitForChangedResult.TimedOut" />
		public bool TimedOut { get; } = timedOut;
	}

	[StructLayout(LayoutKind.Auto)]
	protected readonly struct RenamedContext(
		bool comesFromOutside,
		bool comesFromInside,
		bool goesToInside,
		bool goesToOutside,
		int oldSubDirectoryCount
	)
	{
		public bool ComesFromOutside { get; } = comesFromOutside;

		public bool ComesFromInside { get; } = comesFromInside;

		public bool GoesToInside { get; } = goesToInside;

		public bool GoesToOutside { get; } = goesToOutside;

		public bool ComesFromNested { get; } = oldSubDirectoryCount > 0;
	}
}
