using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Testably.Abstractions.Testing.FileSystem;

namespace Testably.Abstractions.Testing.Helpers;

internal static class ExceptionFactory
{
	internal static UnauthorizedAccessException AccessToPathDenied(string path = "")
		=> new(string.IsNullOrEmpty(path)
			? "Access to the path is denied."
			: $"Access to the path '{path}' is denied.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024891,
#endif
		};

	internal static Win32Exception AccessDeniedWin32(Execute execute)
		=> new(5, execute.IsNetFramework ? "Access is denied" : "Access is denied.");

	internal static ArgumentException AppendAccessOnlyInWriteOnlyMode(
		string paramName = "access")
		=> new($"{nameof(FileMode.Append)} access can be requested only in write-only mode.",
			paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};

	internal static ArgumentException BasePathNotFullyQualified(string paramName)
		=> new("Basepath argument is not fully qualified.", paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};

	internal static IOException CannotCreateFileAsAlreadyExists(Execute execute, string path)
		=> new(
			execute.IsNetFramework
				? $"Cannot create \"{path}\" because a file or directory with the same name already exists."
				: $"Cannot create '{path}' because a file or directory with the same name already exists.",
			execute.IsWindows ? -2147024713 : 17);

	internal static IOException CannotCreateFileWhenAlreadyExists(int hResult)
		=> new("Cannot create a file when that file already exists.", hResult);

	internal static IOException DirectoryDeleteAccessDenied(string message)
		=> new(message);

	internal static ArgumentException DirectoryNameDoesNotExist(
		string path, string paramName = "path")
		=> new($"The directory name '{path}' does not exist.", paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};

	internal static ArgumentException DirectoryNameIsInvalid(
		string path, string paramName = "path")
		=> new($"The directory name {path} is invalid.", paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};

	internal static IOException DirectoryNotEmpty(Execute execute, string path)
	{
		int hResult = 39;
		if (execute.IsWindows)
		{
			hResult = -2147024751;
		}
		else if (execute.IsMac)
		{
			hResult = 66;
		}

		return new IOException($"Directory not empty : '{path}'", hResult);
	}

	internal static DirectoryNotFoundException DirectoryNotFound(string? path = null)
		=> new(path == null
			? "Could not find a part of the path."
			: $"Could not find a part of the path '{path}'.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024893,
#endif
		};

	internal static ArgumentOutOfRangeException EnumValueOutOfRange(string paramName)
		=> new(paramName, "Enum value was out of legal range.");

	internal static FileNotFoundException ErrorReadingTheDirectory(string path)
		=> new($"Error reading the {path} directory.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024894,
#endif
		};

	internal static IOException FileAlreadyExists(string path, int hResult)
		=> new($"The file '{path}' already exists.", hResult);

	internal static ObjectDisposedException FileClosed()
		=> new(null, "Cannot access a closed file.");

	internal static IOException FileNameCannotBeResolved(
		string path, int hResult = -2147022975)
		=> new($"The name of the file cannot be resolved by the system. : '{path}'",
			hResult);

	internal static FileNotFoundException FileNotFound(string? path = null)
		=> new(path == null
			? "Unable to find the specified file."
			: $"Could not find file '{path}'.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024894,
#endif
		};

	internal static IOException FileSharingViolation()
		=> new("The process cannot access the file because it is being used by another process.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024864,
#endif
		};

	internal static IOException FileSharingViolation(string path)
		=> new(
			$"The process cannot access the file '{path}' because it is being used by another process.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024864,
#endif
		};

	internal static IOException FileTooLarge(string path)
		=> new($"File too large : '{path}'");

	internal static ObjectDisposedException HandleIsClosed()
		=> new("SafeHandle", "Safe handle has been closed.");

	internal static ArgumentException HandleIsInvalid(string? paramName = "handle")
		=> new("Invalid handle.", paramName);

	internal static ArgumentException InvalidAccessCombination(
		FileMode mode, FileAccess access)
		=> new($"Combining FileMode: {mode} with FileAccess: {access} is invalid.",
			nameof(access))
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};

	#pragma warning disable MA0015 // Specify the parameter name
	internal static ArgumentException InvalidEnumArgument(
		Execute execute, string argumentName, int value, Type enumType)
		=> execute.IsNetFramework
			? new InvalidEnumArgumentException(argumentName, value, enumType)
			: new ArgumentException(
				$"The value of argument '{argumentName}' ({value}) is invalid for Enum type '{enumType.Name}'.");
	#pragma warning restore MA0015 // Specify the parameter name

	internal static IOException InvalidArgument(string path)
		=> new($"Invalid argument : '{path}'");

	internal static IOException InvalidDirectoryName(string path)
		=> new($"The directory name is invalid: '{path}'")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024629,
#endif
		};

	internal static ArgumentException InvalidDriveName(string paramName = "driveName")
		=> new(
			"Drive name must be a root directory (i.e. 'C:\\') or a drive letter ('C').",
			paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};

	internal static IOException MoveDestinationAlreadyExists(string path)
		=> new($"Cannot create '{path}' because a file or directory with the same name already exists.",
			-2146232800);

	internal static IOException MoveDirectoryBelowFile(string sourcePath)
		=> new($"Could not find a part of the path '{sourcePath}'.", -2146232800);

	internal static IOException MoveDirectoryIntoItself(Execute execute)
		=> execute.IsWindows
			? new IOException("The parameter is incorrect.", -2147024809)
			: new IOException("Invalid argument", 22);

	internal static IOException MoveSourceMustBeDifferentThanDestination()
		=> new("Source and destination path must be different.", -2146232800);

	internal static IOException MoveSourceAndDestinationMustHaveIdenticalRoots()
		=> new("Source and destination path must have identical roots. Move will not work across volumes.",
			-2146232800);

	internal static IOException MoveDestinationBelowFile()
		=> new("The parameter is incorrect.", -2147024809);

	internal static IOException NetworkPathNotFound(string path)
		=> new($"The network path was not found. : '{path}'");

	internal static ArgumentOutOfRangeException NonNegativeNumberRequired(string paramName)
		=> new(paramName, "Non-negative number required.");

	internal static IOException NotEnoughDiskSpace(string name)
		=> new($"There is not enough space on the disk: '{name}'");

	internal static IOException NotSameDevice()
		=> new("The system cannot move the file to a different disk drive.", -2147024879);

	internal static IOException NotSameDevice(string path)
		=> new($"The system cannot move the file to a different disk drive. : '{path}'",
			-2147024879);

	internal static NotSupportedException NotSupportedFileStreamWrapping()
		=> new("You cannot wrap an existing FileStream in the MockFileSystem instance!");

	internal static NotSupportedException NotSupportedSafeFileHandle()
		=> new(
			"You cannot mock a safe file handle in the mocked file system without registering a strategy explicitly. Use `MockFileSystem.WithSafeFileHandleStrategy`!");

	internal static NotSupportedException NotSupportedStopwatchWrapping()
		=> new("You cannot wrap an existing Stopwatch in the MockTimeSystem instance!");

#if FEATURE_PERIODIC_TIMER
	internal static NotSupportedException NotSupportedPeriodicTimerWrapping()
		=> new("You cannot wrap an existing PeriodicTimer in the MockTimeSystem instance!");
#endif

	internal static NotSupportedException NotSupportedTimerWrapping()
		=> new("You cannot wrap an existing Timer in the MockTimeSystem instance!");

	internal static ArgumentException NullCharacterInPath(string paramName)
#if NET8_0_OR_GREATER
		=> new("Null character in path.", paramName);
#else
		=> new("Illegal characters in path.", paramName);
#endif

	internal static ObjectDisposedException ObjectDisposed()
		=> new(null, "Cannot access a disposed object.");

	internal static ObjectDisposedException ObjectDisposed(object instance)
	{
		Type type = instance switch
		{
			FileSystemWatcherMockBase => typeof(FileSystemWatcher),
			_ => instance.GetType(),
		};
#if NETFRAMEWORK
		return new ObjectDisposedException(type.Name);
#else
		return new ObjectDisposedException(type.FullName);
#endif
	}

	internal static PlatformNotSupportedException OperationNotSupportedOnThisPlatform()
		=> new("Operation is not supported on this platform.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233031,
#endif
		};

	internal static ArgumentException PathCannotBeEmpty(Execute execute, string paramName = "path")
	{
		if (execute.IsNetFramework)
		{
			#pragma warning disable MA0015 // Specify the parameter name
			return new ArgumentException(
				"Path cannot be the empty string or all whitespace.")
			{
#if FEATURE_EXCEPTION_HRESULT
				HResult = -2147024809,
#endif
			};
			#pragma warning restore MA0015 // Specify the parameter name
		}

		return new ArgumentException(
			"Path cannot be the empty string or all whitespace.", paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};
	}

	internal static ArgumentException PathHasIllegalCharacters(
		string path, string paramName = "path", int? hResult = -2147024809)
		=> new($"Illegal characters in path '{path}'", paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = hResult ?? -2147024809,
#endif
		};

	internal static IOException PathHasIncorrectSyntax(
		string path, int? hResult = -2147024773)
		=> new(
			$"The filename, directory name, or volume label syntax is incorrect. : '{path}'",
			hResult ?? -2147024773);

	internal static ArgumentException PathIsEmpty(string paramName,
		int hResult = -2147024809)
		=> new("The path is empty.", paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = hResult,
#endif
		};

	internal static ArgumentException PreallocationRequiresNewFile(FileMode mode)
		=> new($"Preallocation size can be requested only for new files. Mode was '{mode}'.",
			nameof(mode));

	internal static ArgumentException PreallocationRequiresWriteAccess(FileAccess access)
		=> new($"Preallocation size can be requested only for write access. Access was '{access}'.",
			nameof(access));

	internal static IOException ProcessCannotAccessTheFile(string path, int hResult)
		=> new(
			$"The process cannot access the file '{path}' because it is being used by another process.",
			hResult);

	internal static IOException ReplaceSourceMustBeDifferentThanDestination(
		string sourcePath, string destinationPath)
		=> new($"The source '{sourcePath}' and destination '{destinationPath}' are the same file.",
			-2146232800);

	internal static IOException ReplaceUnableToMoveReplacement()
		=> new("Unable to move the replacement file to the file to be replaced. The file to be replaced has retained its original name.",
			-2147023720);

	internal static IOException ReplaceUnableToRemoveReplaced()
		=> new("Unable to remove the file to be replaced.", -2147023721);

	#pragma warning disable MA0015 // Specify the parameter name
	internal static ArgumentException SearchPatternCannotContainTwoDots()
		=> new(
			"Search pattern cannot contain \"..\" to move up directories and can be contained only internally in file/directory names, as in \"a..b\".");
	#pragma warning restore MA0015 // Specify the parameter name

	internal static NotSupportedException StreamDoesNotSupportSeeking()
		=> new("Stream does not support seeking.");

	internal static IOException SeekBackwardNotPossibleInAppendMode()
		=> new(
			"Unable seek backward to overwrite data that previously existed in a file opened in Append mode.",
			-2146232800);

	internal static ArgumentException SpanMayNotBeEmpty(string paramName)
		=> new("Span may not be empty.", paramName)
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024809,
#endif
		};

	internal static NotSupportedException StreamDoesNotSupportReading()
		=> new("Stream does not support reading.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233067,
#endif
		};

	internal static NotSupportedException StreamDoesNotSupportWriting()
		=> new("Stream does not support writing.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233067,
#endif
		};

	internal static ArgumentOutOfRangeException TaskDelayOutOfRange(string paramName)
		=> new(paramName,
			"The value needs to be either -1 (signifying an infinite timeout), 0 or a positive integer.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233086,
#endif
		};

	internal static TaskCanceledException TaskWasCanceled()
		=> new("A task was canceled.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233029,
#endif
		};

	internal static ArgumentOutOfRangeException ThreadSleepOutOfRange(string paramName)
		=> new(paramName,
			"Number must be either non-negative and less than or equal to Int32.MaxValue or -1.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233086,
#endif
		};

	internal static void ThrowIfGreaterThan<T>(T value, T other, string paramName)
		where T : IComparable<T>
	{
		if (value.CompareTo(other) > 0)
		{
			throw new ArgumentOutOfRangeException(paramName, value,
				$"{paramName} ('{value}') must be less than or equal to '{other}'.");
		}
	}

	internal static void ThrowIfGreaterThanOrEqual<T>(T value, T other, string paramName)
		where T : IComparable<T>
	{
		if (value.CompareTo(other) >= 0)
		{
			throw new ArgumentOutOfRangeException(paramName, value,
				$"{paramName} ('{value}') must be less than '{other}'.");
		}
	}

	internal static TimeoutException TimeoutExpired(int timeoutMilliseconds)
		=> new(
			$"The timeout of {timeoutMilliseconds}ms expired in the awaitable callback.");

	internal static TimeoutException TimeoutExpired(TimeSpan timeout)
		=> new($"The timeout of {timeout} expired in the awaitable callback.");

	internal static ArgumentOutOfRangeException TimerArgumentOutOfRange(
		string paramName, long value)
#if NET8_0_OR_GREATER
		=> new(paramName, value, $"{paramName} ('{value}') must be greater than or equal to '-1'.");
#else
		=> new(paramName,
			"Number must be either non-negative and less than or equal to Int32.MaxValue or -1.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233086,
#endif
		};
#endif

	internal static TimeoutException TimerCallbackTimeout(int timeout)
		=> new($"The callback of the next timer did not complete in {timeout}ms.");

	internal static TimeoutException StrictTimerCallbackTimeout(string dueTime, TimeSpan timeout)
		=> new(
			$"The callback of the timer due at {dueTime} did not complete in {timeout} while the clock waited for it with a strict timer order. It probably waits for something that only the clock can deliver, e.g. another timer of the same MockTimeSystem, which cannot happen while the clock waits for the callback.");

	internal static TimeoutException TimersNotIdle(int timeout, string busyTimers)
		=> new($"The timers did not become idle in {timeout}ms: {busyTimers}.");

	internal static TimeoutException TimerWaitTimeoutException(int executionCount, int timeout)
		=> new($"The execution count {executionCount} was not reached in {timeout}ms.");

	internal static TimeZoneNotFoundException TimeZoneNotFound(string id)
		=> new($"The time zone ID '{id}' was not found on the local computer.");

	internal static InternalBufferOverflowException TooManyChangesAtOnce(string path)
		=> new($"Too many changes at once in directory:{path}.");

	/// <summary>
	///     On Unix, opening a file through too many symbolic links fails with <c>ELOOP</c>, whose raw error number
	///     becomes the HResult.
	/// </summary>
	internal static IOException TooManyLevelsOfSymbolicLinks(string path, int hResult)
		=> new($"Too many levels of symbolic links : '{path}'", hResult);

	internal static DirectoryNotFoundException WatchedDirectoryDeletedOrMoved(string path)
		=> new($"The directory being watched '{path}' was deleted or moved.");

	internal static UnauthorizedAccessException AccessDenied(string path)
		=> new($"Access to the path '{path}' is denied.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2147024891,
#endif
		};

	internal static IOException IOAccessDenied(string path)
		=> new($"Access to the path '{path}' is denied.", -2147024891);

	internal static PlatformNotSupportedException UnixFileModeNotSupportedOnThisPlatform()
		=> new("Unix file modes are not supported on this platform.")
		{
#if FEATURE_EXCEPTION_HRESULT
			HResult = -2146233031,
#endif
		};

	internal static ArgumentException InvalidUnixCreateMode(string paramName)
		=> new("UnixCreateMode can only be used with file modes that can create a new file.",
			paramName);
}
