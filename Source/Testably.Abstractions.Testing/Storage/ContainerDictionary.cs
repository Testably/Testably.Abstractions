using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace Testably.Abstractions.Testing.Storage;

/// <summary>
///     The containers by their location, guarded by a sequence lock: all writers are serialized, and a
///     <see cref="Change{TResult}" /> with several steps becomes visible to concurrent readers in a single step, as
///     readers retry a lookup that overlapped it.
/// </summary>
/// <remarks>
///     Enumerating is not covered and can observe a change halfway, like enumerating a
///     <see cref="ConcurrentDictionary{TKey,TValue}" />.
/// </remarks>
internal sealed class ContainerDictionary : IEnumerable<KeyValuePair<IStorageLocation, IStorageContainer>>
{
	private readonly ConcurrentDictionary<IStorageLocation, IStorageContainer> _containers = new();

	/// <summary>
	///     Set while a <see cref="Change{TResult}" /> runs, which only happens while holding <see cref="_writeLock" />.
	/// </summary>
	private bool _isChanging;

	/// <summary>
	///     Odd while a <see cref="Change{TResult}" /> modifies the containers.
	/// </summary>
	private int _version;

#if NET9_0_OR_GREATER
	private readonly Lock _writeLock = new();
#else
	private readonly object _writeLock = new();
#endif

	#region IEnumerable<KeyValuePair<IStorageLocation,IStorageContainer>> Members

	/// <inheritdoc cref="IEnumerable.GetEnumerator()" />
	IEnumerator IEnumerable.GetEnumerator()
		=> GetEnumerator();

	/// <inheritdoc cref="IEnumerable{T}.GetEnumerator()" />
	public IEnumerator<KeyValuePair<IStorageLocation, IStorageContainer>> GetEnumerator()
		=> _containers.GetEnumerator();

	#endregion

	/// <summary>
	///     Runs the <paramref name="change" /> while no other writer runs. The reads of the <see cref="Editor" /> see a stable
	///     state, and its modifications become visible to readers together when the <paramref name="change" /> returns.
	/// </summary>
	/// <remarks>
	///     The <paramref name="change" /> must not call back into user code (change callbacks, interceptions): a lookup on
	///     the same thread would wait forever for the change to complete. It should throw only before its first
	///     modification, as modifications are not rolled back.
	/// </remarks>
	public TResult ChangeWithState<TState, TResult>(TState state, Func<Editor, TState, TResult> change)
	{
		lock (_writeLock)
		{
			try
			{
				return change(new Editor(this), state);
			}
			finally
			{
				if (_isChanging)
				{
					_isChanging = false;
					Interlocked.Increment(ref _version);
				}
			}
		}
	}

	/// <inheritdoc cref="ChangeWithState{TState, TResult}(TState, Func{Editor, TState, TResult})" />
	public TResult Change<TResult>(Func<Editor, TResult> change)
		=> ChangeWithState(change, static (editor, c) => c(editor));

	public bool ContainsKey(IStorageLocation location)
		=> TryGetValue(location, out _);

	/// <summary>
	///     Like <see cref="ConcurrentDictionary{TKey,TValue}.GetOrAdd(TKey, Func{TKey,TValue})" />, the
	///     <paramref name="valueFactory" /> runs without holding the lock and can run without its value being added, when
	///     another writer added the <paramref name="location" /> in the meantime.
	/// </summary>
	public IStorageContainer GetOrAdd(IStorageLocation location,
		Func<IStorageLocation, IStorageContainer> valueFactory)
	{
		if (TryGetValue(location, out IStorageContainer? container))
		{
			return container;
		}

		IStorageContainer created = valueFactory(location);
		lock (_writeLock)
		{
			return _containers.GetOrAdd(location, created);
		}
	}

	public bool TryAdd(IStorageLocation location, IStorageContainer container)
	{
		lock (_writeLock)
		{
			return _containers.TryAdd(location, container);
		}
	}

	public bool TryGetValue(IStorageLocation location,
		[NotNullWhen(true)] out IStorageContainer? container)
	{
		int version;
		bool found;
		do
		{
			version = WaitUntilNoChangeIsRunning();
			found = _containers.TryGetValue(location, out container);
			// Keeps the lookup from being reordered after the second read of the version.
			Interlocked.MemoryBarrier();
		} while (Volatile.Read(ref _version) != version);

		return found;
	}

	public bool TryRemove(IStorageLocation location,
		[NotNullWhen(true)] out IStorageContainer? container)
	{
		lock (_writeLock)
		{
			return _containers.TryRemove(location, out container);
		}
	}

	private int WaitUntilNoChangeIsRunning()
	{
		int version = Volatile.Read(ref _version);
		if ((version & 1) == 0)
		{
			return version;
		}

		SpinWait spinWait = new();
		do
		{
			spinWait.SpinOnce();
			version = Volatile.Read(ref _version);
		} while ((version & 1) != 0);

		return version;
	}

	/// <summary>
	///     Reads and modifies the containers within a <see cref="Change{TResult}" />.
	/// </summary>
	internal readonly struct Editor(ContainerDictionary dictionary)
	{
		private readonly ContainerDictionary _dictionary = dictionary;

		public bool TryAdd(IStorageLocation location, IStorageContainer container)
		{
			BeginModification();
			return _dictionary._containers.TryAdd(location, container);
		}

		public bool ContainsKey(IStorageLocation location)
			=> _dictionary._containers.ContainsKey(location);

		public bool Remove(IStorageLocation location)
		{
			BeginModification();
			return _dictionary._containers.TryRemove(location, out _);
		}

		/// <summary>
		///     Finds the spelling of the stored <paramref name="location" />, which differs on a case-insensitive file system.
		/// </summary>
		/// <remarks>
		///     Scans all containers, as the <see cref="ConcurrentDictionary{TKey,TValue}" /> cannot return its keys.
		/// </remarks>
		public bool TryGetKey(IStorageLocation location,
			[NotNullWhen(true)] out IStorageLocation? storedLocation)
		{
			if (_dictionary._containers.ContainsKey(location))
			{
				foreach (KeyValuePair<IStorageLocation, IStorageContainer> item in _dictionary._containers)
				{
					if (!item.Key.Equals(location))
					{
						continue;
					}

					storedLocation = item.Key;
					return true;
				}
			}

			storedLocation = null;
			return false;
		}

		public bool TryGetValue(IStorageLocation location,
			[NotNullWhen(true)] out IStorageContainer? container)
			=> _dictionary._containers.TryGetValue(location, out container);

		private void BeginModification()
		{
			if (_dictionary._isChanging)
			{
				return;
			}

			_dictionary._isChanging = true;
			Interlocked.Increment(ref _dictionary._version);
		}
	}
}
