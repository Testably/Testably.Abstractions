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
using System.IO;
using System.IO.Enumeration;
using System.Threading;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.Testing.Statistics;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     Mocked instance of a <see cref="IFileSystemWatcher" />
/// </summary>
/// <remarks>
///     For more information about the implementation, see
///     <see href="https://github.com/Testably/Testably.Abstractions/blob/main/Docs/FileSystemWatcherMock.md">_/Docs/FileSystemWatcherMock.md</see>
/// </remarks>
/// <devdoc>
///     Listens to the system directory change notifications and
///     raises events when a directory or file within a directory changes.
/// </devdoc>
internal sealed partial class FileSystemWatcherMock : Component, ISupportInitialize, IFileSystemWatcher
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

			RestartForInternalBufferSize();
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
					nameof(value), (int)value, nameof(NotifyFilters)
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

	// Directory being monitored
	private string _directory;

	// Used for synchronization
	private bool _disposed;

	// Flag to note whether we are attached to the thread pool and responding to changes
	private bool _enabled;

	// Filters collection
	private readonly NormalizedFilterCollection _filters;

	// Flag to watch subtree of this directory
	private bool _includeSubdirectories;

	// Are we in init?
	private bool _initializing;

	// Buffer size
	private uint _internalBufferSize = 8192;

	// The watcher reads these instead of the public properties, so that delivering events registers no property
	// access in the statistics.
	private NotifyFilters _notifyFilters = DEFAULT_NOTIFY_FILTERS;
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
	public FileSystemWatcherMock(MockFileSystem fileSystem)
	{
		_fileSystem = fileSystem;
		_filters = new NormalizedFilterCollection(fileSystem);
		_directory = string.Empty;
	}

	/// <devdoc>
	///     Initializes a new instance of the <see cref='System.IO.FileSystemWatcher' /> class,
	///     given the specified directory to monitor.
	/// </devdoc>
	public FileSystemWatcherMock(MockFileSystem fileSystem, string path) : this(fileSystem)
	{
		CheckPathValidity(path);
		_directory = path;
	}

	/// <devdoc>
	///     Initializes a new instance of the <see cref='System.IO.FileSystemWatcher' /> class,
	///     given the specified directory and type of files to monitor.
	/// </devdoc>
	public FileSystemWatcherMock(MockFileSystem fileSystem, string path, string filter) : this(fileSystem, path)
	{
		Filter = filter ?? throw new ArgumentNullException(nameof(filter));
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

#region ISupportInitialize Members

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
			StartRaisingEvents();
		}
	}

#endregion

	/// <inheritdoc cref="IFileSystemWatcher.WaitForChanged(WatcherChangeTypes)" />
	public IWaitForChangedResult WaitForChanged(WatcherChangeTypes changeType)
	{
		using IDisposable registration = RegisterMethod(nameof(WaitForChanged), changeType);

		return WaitForChanged(changeType, Timeout.Infinite);
	}

	/// <inheritdoc cref="IFileSystemWatcher.WaitForChanged(WatcherChangeTypes, int)" />
	public IWaitForChangedResult WaitForChanged(WatcherChangeTypes changeType, int timeout)
	{
		using IDisposable registration = RegisterMethod(nameof(WaitForChanged), changeType, timeout);

		// The full framework implementation doesn't do any argument validation, so
		// none is done here, either.

		TaskCompletionSource<IWaitForChangedResult>? tcs = new();
		FileSystemEventHandler? fseh = null;
		RenamedEventHandler? reh = null;

		// Register the event handlers based on what events are desired.  The full framework
		// doesn't register for the Error event, so this doesn't either.
		if ((changeType
		     & (WatcherChangeTypes.Created
		        | WatcherChangeTypes.Deleted
		        | WatcherChangeTypes.Changed))
		    != 0)
		{
			fseh = (_, e) =>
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
		}

		if (changeType.HasFlag(WatcherChangeTypes.Renamed))
		{
			reh = (_, e) =>
			{
				if ((e.ChangeType & changeType) != 0)
				{
					tcs.TrySetResult(
						new WaitForChangedResultMock(e.ChangeType, e.Name, e.OldName, timedOut: false)
					);
				}
			};

			Renamed += reh;
		}

		try
		{
			// Enable the FSW if it wasn't already.
			bool wasEnabled = EnableRaisingEvents;

			if (!wasEnabled)
			{
				_readsOnce = _fileSystem.Execute.IsNetFramework;
				EnableRaisingEvents = true;
			}

			// Block until an appropriate event arrives or until we timeout.
			Debug.Assert(EnableRaisingEvents, "Expected EnableRaisingEvents to be true");
			tcs.Task.Wait(timeout);

			// Reset the enabled state to what it was.
			EnableRaisingEvents = wasEnabled;
		}
		finally
		{
			_readsOnce = false;

			// Unregister the event handlers.
			if (reh != null)
			{
				Renamed -= reh;
			}

			if (fseh != null)
			{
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

	private static InternalBufferOverflowException CreateBufferOverflowException(
		string directoryPath
	)
		=> ExceptionFactory.TooManyChangesAtOnce(directoryPath);

	private static DirectoryNotFoundException CreateWatchedDirectoryDeletedOrMovedException(
		string directoryPath
	)
		=> ExceptionFactory.WatchedDirectoryDeletedOrMoved(directoryPath);

	/// <inheritdoc cref="Component.Dispose(bool)" />
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				//Stop raising events cleans up managed and
				//unmanaged resources.
				StopRaisingEvents();

				// Clean up managed resources
				_onChangedHandler = null;
				_onCreatedHandler = null;
				_onDeletedHandler = null;
				_onRenamedHandler = null;
				_onErrorHandler = null;
			}
			else
			{
				FinalizeDispose();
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

	private bool MatchesFilter(string filter, string name)
	{
#if NETFRAMEWORK
		// .NET Framework matches with the Win32 rules, always ignores the case and lets "*" and "*.*" match every name.
		return string.Equals(filter, "*", StringComparison.Ordinal)
		       || string.Equals(filter, "*.*", StringComparison.Ordinal)
		       || FileSystemName.MatchesWin32Expression(filter, name, ignoreCase: true);
#else
		return FileSystemName.MatchesSimpleExpression(
			filter, name,
			ignoreCase: _fileSystem.Execute.StringComparisonMode == StringComparison.OrdinalIgnoreCase
		);
#endif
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
	private void NotifyInternalBufferOverflowEvent()
	{
		if (_onErrorHandler != null)
		{
			OnError(new ErrorEventArgs(CreateBufferOverflowException(_directory)));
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
	///     Raises the <see cref='System.IO.FileSystemWatcher.Changed' /> event.
	/// </devdoc>
	private void OnChanged(FileSystemEventArgs e)
		=> InvokeOn(e, _onChangedHandler);

	/// <devdoc>
	///     Raises the <see cref='System.IO.FileSystemWatcher.Created' /> event.
	/// </devdoc>
	private void OnCreated(FileSystemEventArgs e)
		=> InvokeOn(e, _onCreatedHandler);

	/// <devdoc>
	///     Raises the <see cref='System.IO.FileSystemWatcher.Deleted' /> event.
	/// </devdoc>
	private void OnDeleted(FileSystemEventArgs e)
		=> InvokeOn(e, _onDeletedHandler);

	/// <devdoc>
	///     Raises the <see cref='System.IO.FileSystemWatcher.Error' /> event.
	/// </devdoc>
	private void OnError(ErrorEventArgs e)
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
	private void Restart()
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
			throw ExceptionFactory.ObjectDisposed(this);
		}

		StartRaisingEvents();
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

	private sealed class NormalizedFilterCollection : Collection<string>
	{
		private readonly MockFileSystem _fileSystem;

		internal NormalizedFilterCollection(MockFileSystem fileSystem) : base(new ImmutableStringList())
		{
			_fileSystem = fileSystem;
		}

		internal string[] GetFilters() => ((ImmutableStringList)Items).Items;

		protected override void InsertItem(int index, string item)
			=> base.InsertItem(index, Normalize(item));

		protected override void SetItem(int index, string item)
			=> base.SetItem(index, Normalize(item));

		private string Normalize(string item)
		{
#if NETFRAMEWORK
			return string.IsNullOrEmpty(item) ? DEFAULT_FILTER : item;
#else
			return string.IsNullOrEmpty(item)
			       || string.Equals(item, "*.*", _fileSystem.Execute.StringComparisonMode)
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

	private readonly struct WaitForChangedResultMock(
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
}
