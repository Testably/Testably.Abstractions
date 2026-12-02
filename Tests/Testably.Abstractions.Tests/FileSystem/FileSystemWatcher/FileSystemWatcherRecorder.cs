using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Testably.Abstractions.Tests.FileSystem.FileSystemWatcher;

/// <summary>
///     Records all events of an <see cref="IFileSystemWatcher" /> to allow asserting on the
///     events that happened and on those that did not.
/// </summary>
internal sealed class FileSystemWatcherRecorder : IDisposable
{
	private readonly List<(WatcherChangeTypes ChangeType, string? Name)> _events = [];
	private readonly IFileSystemWatcher _fileSystemWatcher;
	private bool _isDisposed;

	public FileSystemWatcherRecorder(IFileSystemWatcher fileSystemWatcher)
	{
		_fileSystemWatcher = fileSystemWatcher;
		fileSystemWatcher.Created += OnEvent;
		fileSystemWatcher.Changed += OnEvent;
		fileSystemWatcher.Deleted += OnEvent;
		fileSystemWatcher.Renamed += OnRenamed;
	}

	/// <summary>
	///     A snapshot of the events recorded so far.
	/// </summary>
	public (WatcherChangeTypes ChangeType, string? Name)[] Events
	{
		get
		{
			lock (_events)
			{
				return _events.ToArray();
			}
		}
	}

	/// <summary>
	///     Polls until the <paramref name="predicate" /> holds for the recorded events or the
	///     <paramref name="timeoutInMilliseconds" /> elapsed.
	/// </summary>
	public async Task<bool> WaitUntil(
		Func<(WatcherChangeTypes ChangeType, string? Name)[], bool> predicate,
		int timeoutInMilliseconds,
		CancellationToken cancellationToken)
	{
		DateTime end = DateTime.UtcNow.AddMilliseconds(timeoutInMilliseconds);
		while (!predicate(Events))
		{
			if (DateTime.UtcNow > end)
			{
				return false;
			}

			await Task.Delay(10, cancellationToken);
		}

		return true;
	}

	#region IDisposable Members

	/// <inheritdoc cref="IDisposable.Dispose()" />
	public void Dispose()
	{
		if (_isDisposed)
		{
			return;
		}

		_isDisposed = true;
		_fileSystemWatcher.Created -= OnEvent;
		_fileSystemWatcher.Changed -= OnEvent;
		_fileSystemWatcher.Deleted -= OnEvent;
		_fileSystemWatcher.Renamed -= OnRenamed;
	}

	#endregion

	private void OnEvent(object sender, FileSystemEventArgs eventArgs)
	{
		lock (_events)
		{
			_events.Add((eventArgs.ChangeType, eventArgs.Name));
		}
	}

	private void OnRenamed(object sender, RenamedEventArgs eventArgs)
		=> OnEvent(sender, eventArgs);
}

internal static class FileSystemWatcherSubscriptionExtensions
{
	/// <summary>
	///     Calls <paramref name="callback" /> for every event of the given <paramref name="changeType" />.
	/// </summary>
	public static void Subscribe(this IFileSystemWatcher fileSystemWatcher,
		WatcherChangeTypes changeType, Action callback)
	{
		void Handler(object sender, FileSystemEventArgs eventArgs)
		{
			callback();
		}

		switch (changeType)
		{
			case WatcherChangeTypes.Created:
				fileSystemWatcher.Created += Handler;
				break;
			case WatcherChangeTypes.Changed:
				fileSystemWatcher.Changed += Handler;
				break;
			case WatcherChangeTypes.Deleted:
				fileSystemWatcher.Deleted += Handler;
				break;
			case WatcherChangeTypes.Renamed:
				fileSystemWatcher.Renamed += (_, _) => callback();
				break;
			default:
				throw new ArgumentOutOfRangeException(nameof(changeType), changeType, null);
		}
	}
}
