using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Testably.Abstractions.Helpers;
using Testably.Abstractions.Testing.Helpers;
using Testably.Abstractions.Testing.Statistics;
using Testably.Abstractions.Testing.Storage;

namespace Testably.Abstractions.Testing.FileSystem;

/// <summary>
///     A mocked file stream in the <see cref="InMemoryStorage" />.
/// </summary>
internal sealed class FileStreamMock : FileSystemStream, IFileSystemExtensibility
{
	/// <inheritdoc cref="FileSystemStream.CanRead" />
	public override bool CanRead
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(CanRead), PropertyAccess.Get);

			return _access.HasFlag(FileAccess.Read);
		}
	}

	/// <inheritdoc cref="FileSystemStream.CanSeek" />
	public override bool CanSeek
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(CanSeek), PropertyAccess.Get);

			return _canSeek && base.CanSeek;
		}
	}

	/// <inheritdoc cref="FileSystemStream.CanTimeout" />
	public override bool CanTimeout
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(CanTimeout), PropertyAccess.Get);

			return base.CanTimeout;
		}
	}

	/// <inheritdoc cref="FileSystemStream.CanWrite" />
	public override bool CanWrite
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(CanWrite), PropertyAccess.Get);

			return _access.HasFlag(FileAccess.Write);
		}
	}

	/// <inheritdoc cref="FileSystemStream.IsAsync" />
	public override bool IsAsync
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(IsAsync), PropertyAccess.Get);

			return base.IsAsync;
		}
	}

	/// <inheritdoc cref="FileSystemStream.Length" />
	public override long Length
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(Length), PropertyAccess.Get);

			ThrowIfNotSeekable();
			return base.Length;
		}
	}

	/// <inheritdoc cref="FileSystemStream.Name" />
	public override string Name
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(Name), PropertyAccess.Get);

			return base.Name;
		}
	}

	/// <inheritdoc cref="FileSystemStream.Position" />
	public override long Position
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(Position), PropertyAccess.Get);

			ThrowIfNotSeekable();
			return base.Position;
		}
		set
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(Position), PropertyAccess.Set);

			ThrowIfNotSeekable();
			base.Position = value;
		}
	}

	/// <inheritdoc cref="FileSystemStream.ReadTimeout" />
	public override int ReadTimeout
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(ReadTimeout), PropertyAccess.Get);

			return base.ReadTimeout;
		}
		set
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(ReadTimeout), PropertyAccess.Set);

			base.ReadTimeout = value;
		}
	}

	/// <inheritdoc cref="FileSystemStream.WriteTimeout" />
	public override int WriteTimeout
	{
		get
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(WriteTimeout), PropertyAccess.Get);

			return base.WriteTimeout;
		}
		set
		{
			using IDisposable registration = _fileSystem.StatisticsRegistration
				.FileStream.RegisterPathProperty(_location.FullPath,
					nameof(WriteTimeout), PropertyAccess.Set);

			base.WriteTimeout = value;
		}
	}

	private readonly FileAccess _access;
	private readonly IDisposable _accessLock;
	private readonly bool _canSeek = true;
	private readonly IStorageContainer _container;
	private readonly MockFileSystem _fileSystem;

	/// <summary>
	///     The opened file, which is the final target when the stream was opened through a symbolic link.
	/// </summary>
	private readonly IStorageLocation _fileLocation;

	private readonly long _initialPosition;
	private bool _isContentChanged;
	private bool _isDisposed;
	private readonly IStorageLocation _location;
	private readonly FileMode _mode;
	private readonly FileOptions _options;
	private readonly SafeFileHandle? _ownedHandle;
	private readonly List<(long Start, long End)> _pendingWrites = new();
	private readonly MemoryStream _stream;

	internal FileStreamMock(MockFileSystem fileSystem,
		string? path,
		FileMode mode,
		FileAccess access,
		FileShare share = FileShare.Read,
		int bufferSize = 4096,
		FileOptions options = FileOptions.None
#if FEATURE_FILESYSTEM_UNIXFILEMODE
		,UnixFileMode? unixFileMode = null
#endif
		,bool adoptHandle = false
	)
		: this(new MemoryStream(),
			fileSystem,
			path.EnsureValidFormat(fileSystem, nameof(path)),
			mode,
			access,
			share,
			bufferSize,
			options
#if FEATURE_FILESYSTEM_UNIXFILEMODE
			,unixFileMode
#endif
			,adoptHandle
		)
	{
	}

	#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
	private FileStreamMock(MemoryStream stream,
		MockFileSystem fileSystem,
		string? path,
		FileMode mode,
		FileAccess access,
		FileShare share,
		int bufferSize,
		FileOptions options
#if FEATURE_FILESYSTEM_UNIXFILEMODE
		,UnixFileMode? unixFileMode
#endif
		,bool adoptHandle
	)
		: base(
			stream,
			path == null ? "" : fileSystem.Execute.Path.GetFullPath(path),
			options.HasFlag(FileOptions.Asynchronous) && SupportsAsync(fileSystem))
	{
		FileModeHelper.ThrowIfInvalidModeAccess(mode, access);

		_stream = stream;
		_fileSystem = fileSystem;
		_mode = mode;
		_access = access;
		_ = bufferSize;
		_options = options;
		_initialPosition = base.Position;

		_location = _fileSystem.Storage.GetLocation(base.Name);
		IStorageContainer file = FileModeHelper.GetFileContainer(_fileSystem,
			_location, mode, access, out _fileLocation, this);
#if FEATURE_FILESYSTEM_UNIXFILEMODE
		if (unixFileMode.HasValue)
		{
			if (_mode.Equals(FileMode.Truncate) || _mode.Equals(FileMode.Open))
			{
				throw ExceptionFactory.InvalidUnixCreateMode(nameof(unixFileMode));
			}
			
			file.UnixFileMode = unixFileMode.Value;
		}
#endif

		_accessLock = adoptHandle
			? FileHandle.Ignore
			: file.RequestAccess(access, share);

		_container = file;

		InitializeStream();
	}
	#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high

	/// <summary>
	///     Wraps the file that <paramref name="handle" /> holds open instead of opening its path again, so the stream
	///     works after the file was deleted and shares the handle's lock. Like a <see cref="FileStream" />, the stream
	///     owns the handle and closes it when disposed.
	/// </summary>
	internal FileStreamMock(MockFileSystem fileSystem,
		SafeFileHandle handle,
		IStorageContainer container,
		IStorageLocation location,
		FileAccess access,
		bool isAsync,
		bool canSeek = true)
		: this(new MemoryStream(), fileSystem, handle, container, location, access, isAsync,
			canSeek)
	{
	}

	private FileStreamMock(MemoryStream stream,
		MockFileSystem fileSystem,
		SafeFileHandle handle,
		IStorageContainer container,
		IStorageLocation location,
		FileAccess access,
		bool isAsync,
		bool canSeek)
		: base(stream, location.FullPath, isAsync && SupportsAsync(fileSystem))
	{
		_canSeek = canSeek;
		_stream = stream;
		_fileSystem = fileSystem;
		_mode = FileMode.Open;
		_access = access;
		_options = isAsync ? FileOptions.Asynchronous : FileOptions.None;
		_initialPosition = base.Position;
		_location = location;
		_fileLocation = location;
		_container = container;
		_accessLock = FileHandle.Ignore;
		_ownedHandle = handle;

		InitializeStream();
	}

	#region IFileSystemExtensibility Members

	/// <inheritdoc cref="RetrieveMetadata{T}(string)" />
	public T? RetrieveMetadata<T>(string key)
		=> _container.Extensibility.RetrieveMetadata<T>(key);

	/// <inheritdoc cref="StoreMetadata{T}(string, T)" />
	public void StoreMetadata<T>(string key, T? value)
		=> _container.Extensibility.StoreMetadata(key, value);

	/// <inheritdoc cref="IFileSystemExtensibility.TryGetWrappedInstance{T}" />
	public bool TryGetWrappedInstance<T>([NotNullWhen(true)] out T? wrappedInstance)
		=> _container.Extensibility.TryGetWrappedInstance(out wrappedInstance);

	#endregion

	/// <inheritdoc cref="FileSystemStream.BeginRead(byte[], int, int, AsyncCallback?, object?)" />
	public override IAsyncResult BeginRead(byte[] buffer,
		int offset,
		int count,
		AsyncCallback? callback,
		object? state)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(BeginRead),
				buffer, offset, count, callback, state);

		ThrowIfDisposed();
		if (!CanRead)
		{
			throw ExceptionFactory.StreamDoesNotSupportReading();
		}

		return base.BeginRead(buffer, offset, count, callback, state);
	}

	/// <inheritdoc cref="FileSystemStream.BeginWrite(byte[], int, int, AsyncCallback?, object?)" />
	public override IAsyncResult BeginWrite(byte[] buffer,
		int offset,
		int count,
		AsyncCallback? callback,
		object? state)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(BeginWrite),
				buffer, offset, count, callback, state);

		ThrowIfDisposed();
		if (!CanWrite)
		{
			throw ExceptionFactory.StreamDoesNotSupportWriting();
		}

		long position = base.Position;
		FlushWhenWriteIsDisjoint(position, count);
		IAsyncResult result = base.BeginWrite(buffer, offset, count, callback, state);
		TrackWrite(position, count);
		return result;
	}

	/// <inheritdoc cref="FileSystemStream.Close()" />
	public override void Close()
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Close));

		base.Close();
	}

	/// <inheritdoc cref="FileSystemStream.CopyTo(Stream, int)" />
	public override void CopyTo(Stream destination, int bufferSize)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(CopyTo),
				destination, bufferSize);

		if (!_fileSystem.Execute.IsWindows)
		{
			_container.AdjustTimes(TimeAdjustments.LastAccessTime);
		}

		base.CopyTo(destination, bufferSize);
	}

	/// <inheritdoc cref="FileSystemStream.CopyToAsync(Stream, int, CancellationToken)" />
	public override async Task CopyToAsync(Stream destination, int bufferSize,
		CancellationToken cancellationToken)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(CopyToAsync),
				destination, bufferSize, cancellationToken);

		_container.AdjustTimes(TimeAdjustments.LastAccessTime);
		await base.CopyToAsync(destination, bufferSize, cancellationToken);
	}

	/// <inheritdoc cref="FileSystemStream.EndRead(IAsyncResult)" />
	public override int EndRead(IAsyncResult asyncResult)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(EndRead),
				asyncResult);

		return base.EndRead(asyncResult);
	}

	/// <inheritdoc cref="FileSystemStream.EndWrite(IAsyncResult)" />
	public override void EndWrite(IAsyncResult asyncResult)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(EndWrite),
				asyncResult);

		_isContentChanged = true;
		base.EndWrite(asyncResult);
	}

	/// <inheritdoc cref="FileSystemStream.Flush()" />
	public override void Flush()
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Flush));

		ThrowIfDisposed();
		InternalFlush();
	}

	/// <inheritdoc cref="FileSystemStream.Flush(bool)" />
	public override void Flush(bool flushToDisk)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Flush),
				flushToDisk);

		Flush();
	}

	/// <inheritdoc cref="FileSystemStream.FlushAsync(CancellationToken)" />
	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(FlushAsync),
				cancellationToken);

		if (cancellationToken.IsCancellationRequested)
		{
			throw ExceptionFactory.TaskWasCanceled();
		}

		Flush();
		return Task.CompletedTask;
	}

	/// <inheritdoc cref="FileSystemStream.Read(byte[], int, int)" />
	public override int Read(byte[] buffer, int offset, int count)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Read),
				buffer, offset, count);

		if (!CanRead)
		{
			throw ExceptionFactory.StreamDoesNotSupportReading();
		}

		if (!_fileSystem.Execute.IsWindows)
		{
			_container.AdjustTimes(TimeAdjustments.LastAccessTime);
		}

		return base.Read(buffer, offset, count);
	}

#if FEATURE_SPAN
	/// <inheritdoc cref="FileSystemStream.Read(Span{byte})" />
	public override int Read(Span<byte> buffer)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Read),
				buffer);

		if (!CanRead)
		{
			throw ExceptionFactory.StreamDoesNotSupportReading();
		}

		if (!_fileSystem.Execute.IsWindows)
		{
			_container.AdjustTimes(TimeAdjustments.LastAccessTime);
		}

		return base.Read(buffer);
	}
#endif

	/// <inheritdoc cref="FileSystemStream.ReadAsync(byte[], int, int, CancellationToken)" />
	public override async Task<int> ReadAsync(byte[] buffer, int offset, int count,
		CancellationToken cancellationToken)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(ReadAsync),
				buffer, offset, count, cancellationToken);

		if (!CanRead)
		{
			throw ExceptionFactory.StreamDoesNotSupportReading();
		}

		if (!_fileSystem.Execute.IsWindows)
		{
			_container.AdjustTimes(TimeAdjustments.LastAccessTime);
		}

		return await base.ReadAsync(buffer, offset, count, cancellationToken);
	}

#if FEATURE_SPAN
	/// <inheritdoc cref="FileSystemStream.ReadAsync(Memory{byte}, CancellationToken)" />
	public override async ValueTask<int> ReadAsync(Memory<byte> buffer,
		CancellationToken cancellationToken = new())
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(ReadAsync),
				buffer, cancellationToken);

		if (!CanRead)
		{
			throw ExceptionFactory.StreamDoesNotSupportReading();
		}

		if (!_fileSystem.Execute.IsWindows)
		{
			_container.AdjustTimes(TimeAdjustments.LastAccessTime);
		}

		return await base.ReadAsync(buffer, cancellationToken);
	}
#endif

	/// <inheritdoc cref="FileSystemStream.ReadByte()" />
	public override int ReadByte()
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(ReadByte));

		if (!CanRead)
		{
			throw ExceptionFactory.StreamDoesNotSupportReading();
		}

		if (!_fileSystem.Execute.IsWindows)
		{
			_container.AdjustTimes(TimeAdjustments.LastAccessTime);
		}

		return base.ReadByte();
	}

	/// <inheritdoc cref="FileSystemStream.Seek(long, SeekOrigin)" />
	public override long Seek(long offset, SeekOrigin origin)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Seek),
				offset, origin);

		ThrowIfNotSeekable();
		if (_mode == FileMode.Append && offset <= _initialPosition)
		{
			throw ExceptionFactory.SeekBackwardNotPossibleInAppendMode();
		}

		return base.Seek(offset, origin);
	}

	/// <inheritdoc cref="FileSystemStream.SetLength(long)" />
	public override void SetLength(long value)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(SetLength),
				value);

		ThrowIfDisposed();
		ThrowIfNotSeekable();
		if (!CanWrite)
		{
			throw ExceptionFactory.StreamDoesNotSupportWriting();
		}

		long previousLength = Length;
		base.SetLength(value);
		if (value != previousLength)
		{
			_isContentChanged = true;
			InternalFlush();
		}
	}

	/// <inheritdoc cref="FileSystemStream.ToString()" />
	public override string? ToString()
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(ToString));

		return base.ToString();
	}

	/// <inheritdoc cref="FileSystemStream.Write(byte[], int, int)" />
	public override void Write(byte[] buffer, int offset, int count)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Write),
				buffer, offset, count);

		if (!CanWrite)
		{
			throw ExceptionFactory.StreamDoesNotSupportWriting();
		}

		long position = base.Position;
		FlushWhenWriteIsDisjoint(position, count);
		base.Write(buffer, offset, count);
		TrackWrite(position, count);
		_isContentChanged = true;
	}

#if FEATURE_SPAN
	/// <inheritdoc cref="FileSystemStream.Write(ReadOnlySpan{byte})" />
	public override void Write(ReadOnlySpan<byte> buffer)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(Write),
				buffer);

		if (!CanWrite)
		{
			throw ExceptionFactory.StreamDoesNotSupportWriting();
		}

		long position = base.Position;
		FlushWhenWriteIsDisjoint(position, buffer.Length);
		base.Write(buffer);
		TrackWrite(position, buffer.Length);
		_isContentChanged = true;
	}
#endif

	/// <inheritdoc cref="FileSystemStream.WriteAsync(byte[], int, int, CancellationToken)" />
	public override async Task WriteAsync(byte[] buffer, int offset, int count,
		CancellationToken cancellationToken)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(WriteAsync),
				buffer, offset, count, cancellationToken);

		if (!CanWrite)
		{
			throw ExceptionFactory.StreamDoesNotSupportWriting();
		}

		long position = base.Position;
		FlushWhenWriteIsDisjoint(position, count);
		await base.WriteAsync(buffer, offset, count, cancellationToken);
		TrackWrite(position, count);
		_isContentChanged = true;
	}

#if FEATURE_SPAN
	/// <inheritdoc cref="FileSystemStream.WriteAsync(ReadOnlyMemory{byte}, CancellationToken)" />
	public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,
		CancellationToken cancellationToken = new())
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(WriteAsync),
				buffer, cancellationToken);

		if (!CanWrite)
		{
			throw ExceptionFactory.StreamDoesNotSupportWriting();
		}

		long position = base.Position;
		FlushWhenWriteIsDisjoint(position, buffer.Length);
		await base.WriteAsync(buffer, cancellationToken);
		TrackWrite(position, buffer.Length);
		_isContentChanged = true;
	}
#endif

	/// <inheritdoc cref="FileSystemStream.WriteByte(byte)" />
	public override void WriteByte(byte value)
	{
		using IDisposable registration = _fileSystem.StatisticsRegistration
			.FileStream.RegisterPathMethod(_location.FullPath, nameof(WriteByte),
				value);

		if (!CanWrite)
		{
			throw ExceptionFactory.StreamDoesNotSupportWriting();
		}

		long position = base.Position;
		FlushWhenWriteIsDisjoint(position, 1L);
		base.WriteByte(value);
		TrackWrite(position, 1L);
		_isContentChanged = true;
	}

	/// <inheritdoc cref="FileSystemStream.Dispose(bool)" />
	protected override void Dispose(bool disposing)
	{
		if (_isDisposed)
		{
			return;
		}

		_container.BytesChanged -= OnBytesChanged;
		_accessLock.Dispose();
		InternalFlush(true);
		base.Dispose(disposing);
		OnClose();
		_ownedHandle?.Dispose();
		_isDisposed = true;
	}

	private void InitializeStream()
	{
		_container.BytesChanged += OnBytesChanged;
		if (_mode != FileMode.Create &&
		    _mode != FileMode.Truncate)
		{
			byte[] existingContents = _container.GetBytes();
			_stream.Write(existingContents, 0, existingContents.Length);
			_stream.Seek(0, _mode == FileMode.Append
				? SeekOrigin.End
				: SeekOrigin.Begin);
		}
		else
		{
			_isContentChanged = true;
		}
	}

	/// <summary>
	///     Persists the pending writes when the write at <paramref name="position" /> does not
	///     adjoin them, like the real <c>FileStream</c> flushes its buffer on a reposition.
	///     Called before the write, so the not yet written bytes are not published.
	/// </summary>
	private void FlushWhenWriteIsDisjoint(long position, long count)
	{
		long end = position + count;
		if (_pendingWrites.Count > 0 &&
		    (position > _pendingWrites[_pendingWrites.Count - 1].End ||
		     end < _pendingWrites[0].Start))
		{
			InternalFlush();
		}
	}

	/// <summary>
	///     Records the range of a write, so <see cref="OnBytesChanged" /> can preserve it when
	///     the underlying container changes. Called only after the wrapped stream accepted the
	///     write, so a write with rejected arguments leaves no pending range behind.
	/// </summary>
	private void TrackWrite(long position, long count)
	{
		long end = position + count;
		int index = 0;
		while (index < _pendingWrites.Count && _pendingWrites[index].End < position)
		{
			index++;
		}

		while (index < _pendingWrites.Count && _pendingWrites[index].Start <= end)
		{
			position = Math.Min(position, _pendingWrites[index].Start);
			end = Math.Max(end, _pendingWrites[index].End);
			_pendingWrites.RemoveAt(index);
		}

		_pendingWrites.Insert(index, (position, end));
	}

	/// <param name="isDisposing">
	///     When the stream is disposed, its buffer is no longer written to, so the container can take it over
	///     instead of a copy, if it holds exactly the new file content.
	/// </param>
	private void InternalFlush(bool isDisposing = false)
	{
		if (!_isContentChanged)
		{
			return;
		}

		_isContentChanged = false;
		long length = base.Length;
		long containerLength = _container.GetBytes().Length;
		byte[] buffer = _stream.GetBuffer();
		bool canAdoptBuffer = isDisposing && buffer.Length == length;
		if (_pendingWrites.Count > 0 &&
		    _pendingWrites[_pendingWrites.Count - 1].End <= length &&
		    (length == containerLength ||
		     (length > containerLength &&
		      _pendingWrites[_pendingWrites.Count - 1].End == length)))
		{
			long start = _pendingWrites[0].Start;
			int count = (int)(_pendingWrites[_pendingWrites.Count - 1].End - start);
			_pendingWrites.Clear();
			if (!canAdoptBuffer || count != length)
			{
				_container.WriteRange(buffer, (int)start, count, start);
				return;
			}
		}

		_pendingWrites.Clear();
		if (canAdoptBuffer)
		{
			// Closed before publishing, so that nothing can write to the adopted buffer, even when publishing throws.
			_stream.Dispose();
			_container.WriteBytes(buffer);
			return;
		}

		_container.WriteBytes(_stream.ToArray());
	}

	private void OnBytesChanged(object? sender, EventArgs e)
	{
		if (e is BytesChangedEventArgs rangeUpdate)
		{
			ApplyRangeUpdate(rangeUpdate.Content, rangeUpdate.Offset, rangeUpdate.Count);
			return;
		}

		byte[] existingContents = _container.GetBytes();
		long position = _stream.Position;
		List<(long Start, byte[] Data)> pendingWrites = new(_pendingWrites.Count);
		foreach ((long start, long end) in _pendingWrites)
		{
			long length = Math.Min(end, _stream.Length) - start;
			if (length <= 0)
			{
				continue;
			}

			byte[] data = new byte[length];
			_stream.Position = start;
			_ = _stream.Read(data, 0, (int)length);
			pendingWrites.Add((start, data));
		}

		_stream.Position = 0;
		_stream.Write(existingContents, 0, existingContents.Length);
		_stream.SetLength(existingContents.Length);
		foreach ((long start, byte[] data) in pendingWrites)
		{
			_stream.Position = start;
			_stream.Write(data, 0, data.Length);
		}

		_stream.Position = position;
	}

	/// <summary>
	///     Applies a ranged update of the underlying container to the local stream without
	///     processing the complete file content, preserving the own pending writes that overlap
	///     the changed range.
	/// </summary>
	private void ApplyRangeUpdate(byte[] content, long offset, int count)
	{
		long position = _stream.Position;
		long end = offset + count;
		List<(long Start, byte[] Data)> pendingWrites = new(_pendingWrites.Count);
		foreach ((long pendingStart, long pendingEnd) in _pendingWrites)
		{
			long overlapStart = Math.Max(pendingStart, offset);
			long overlapEnd = Math.Min(Math.Min(pendingEnd, _stream.Length), end);
			if (overlapEnd <= overlapStart)
			{
				continue;
			}

			byte[] data = new byte[overlapEnd - overlapStart];
			_stream.Position = overlapStart;
			_ = _stream.Read(data, 0, data.Length);
			pendingWrites.Add((overlapStart, data));
		}

		_stream.Position = offset;
		_stream.Write(content, (int)offset, count);
		foreach ((long start, byte[] data) in pendingWrites)
		{
			_stream.Position = start;
			_stream.Write(data, 0, data.Length);
		}

		_stream.Position = position;
	}

	private void OnClose()
	{
		if (_options.HasFlag(FileOptions.DeleteOnClose))
		{
			// Windows deletes the opened file, which is the target of a symbolic link, while Unix unlinks the
			// opened path.
			_fileSystem.Storage.DeleteContainer(
				_fileSystem.Execute.IsWindows ? _fileLocation : _fileSystem.Storage.GetLocation(Name),
				FileSystemTypes.File);
		}
	}

	/// <summary>
	///     Since .NET 11, Unix opens regular files without <c>O_NONBLOCK</c>, so their streams are never asynchronous.
	/// </summary>
	private static bool SupportsAsync(MockFileSystem fileSystem)
	{
#if FEATURE_FILESTREAM_ASYNC_ONLY_ON_WINDOWS
		return fileSystem.Execute.IsWindows;
#else
		_ = fileSystem;
		return true;
#endif
	}

	private void ThrowIfDisposed()
	{
		// A stream on a handle cannot be used once the handle is closed, even before the stream is disposed.
		if (_isDisposed || _ownedHandle is { IsClosed: true })
		{
			throw ExceptionFactory.FileClosed();
		}
	}

	private void ThrowIfNotSeekable()
	{
		if (!_canSeek)
		{
			throw ExceptionFactory.StreamDoesNotSupportSeeking();
		}
	}
}
