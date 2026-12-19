using System;
using System.IO;
using System.IO.Abstractions;
using System.Linq;
using System.Threading;
using Testably.Abstractions.Testing;
using Testably.Abstractions.Testing.Initializer;

namespace Testably.Abstractions.TestHelpers;

[Retry(1)]
public abstract class FileSystemTestBase : IDisposable
{
	/// <summary>
	///     The delay in milliseconds when wanting to ensure a timeout in the test.
	/// </summary>
	public const int EnsureTimeout = 500;

	/// <summary>
	///     The delay in milliseconds when expecting a success in the test.
	/// </summary>
	public const int ExpectSuccess = 30000;

	/// <summary>
	///     The delay in milliseconds when expecting a timeout in the test.
	/// </summary>
	public const int ExpectTimeout = 30;

	/// <summary>
	///     The base path of the <see cref="FileSystem" />, which is used for all file system operations in the test.
	/// </summary>
	/// <remarks>
	///     It will be set to a random temporary path for each test, which is automatically cleaned up after the test
	///     execution. You can use it to create files and directories for testing. It is guaranteed that the base path is empty
	///     at the beginning of the test, so you can safely create files and directories without worrying about conflicts with
	///     existing files or directories.
	/// </remarks>
	public string BasePath { get; private set; }

	/// <summary>
	///     A cancellation token that can be used to cancel the test execution when it takes too long.
	/// </summary>
	public CancellationToken CancellationToken { get; }

	/// <summary>
	///     The file system to test.
	/// </summary>
	public IFileSystem FileSystem { get; }

	/// <summary>
	///     The test environment used when simulating other operating systems.
	/// </summary>
	public Test Test { get; }

	/// <summary>
	///     The time system associdated with the <see cref="FileSystem" />.
	/// </summary>
	public ITimeSystem TimeSystem { get; }

	private readonly IDirectoryCleaner _directoryCleaner;
	private string? _otherVolumeDirectory;
	private string? _otherVolumeRootToRemove;

	protected FileSystemTestBase(FileSystemTestData testData)
	{
		(FileSystem, TimeSystem) = testData.GetAbstractions();
		_directoryCleaner = testData.GetDirectoryCleaner(FileSystem);
		BasePath = _directoryCleaner.BasePath;
		Test = testData.GetTest();
		CancellationToken = TestContext.Current!.Execution.CancellationToken;
	}

	#region IDisposable Members

	/// <inheritdoc />
	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	#endregion

	/// <summary>
	///     Creates an empty directory on another volume than <see cref="BasePath" />, which is removed after the test, and
	///     skips the test when the file system has no other volume.
	/// </summary>
	/// <remarks>
	///     The real file system uses <see cref="Settings.OtherVolumePath" />, see <see cref="Settings.OtherVolumeTests" />.
	///     The Windows mocks use a mock drive; the Linux and macOS mocks have a single volume and skip the test.
	/// </remarks>
	public string CreateDirectoryOnOtherVolume()
	{
		string? root;
		if (FileSystem is MockFileSystem mockFileSystem)
		{
			Skip.IfNot(Test.RunsOnWindows,
				"The mock cannot simulate mount points on Linux and macOS yet, see https://github.com/Testably/Testably.Abstractions/issues/1234.");
			root = "Y:\\";
			mockFileSystem.WithDrive(root);
		}
		else
		{
#if DEBUG
			Skip.If(Settings.OtherVolumeTests != Settings.TestSettingStatus.AlwaysEnabled
			        || Settings.OtherVolumePath == null,
				$"Tests on another volume are {Settings.OtherVolumeTests}. You can enable them by setting the corresponding settings and a directory on another volume in Testably.Abstractions.TestHelpers.Settings.");
			root = Settings.OtherVolumePath;
#else
			Skip.If(Settings.OtherVolumeTests == Settings.TestSettingStatus.AlwaysDisabled,
				$"Tests on another volume are {Settings.OtherVolumeTests}. You can enable them by setting the corresponding settings in Testably.Abstractions.TestHelpers.Settings.");
			root = Settings.OtherVolumePath ?? OtherVolume.Root;
			Skip.If(root == null, "No writable second volume found.");
#endif
		}

		if (!FileSystem.Directory.Exists(root!))
		{
			_otherVolumeRootToRemove = root;
		}

		_otherVolumeDirectory = FileSystem.Path.Combine(root!, "Testably-" + Guid.NewGuid().ToString("N"));
		FileSystem.Directory.CreateDirectory(_otherVolumeDirectory);
		return _otherVolumeDirectory;
	}

	/// <summary>
	///     Runs the <paramref name="action" /> again while a virus scanner holds a file open, which makes moves on the real
	///     file system on Windows fail for a short time.
	/// </summary>
	public static void RetryWhileLocked(Action action)
	{
		const int maxAttempts = 50;
		for (int attempt = 1; attempt <= maxAttempts; attempt++)
		{
			try
			{
				action();
				return;
			}
			catch (Exception exception) when (attempt < maxAttempts && IsLocked(exception))
			{
				Thread.Sleep(10);
			}
		}
	}

	private static bool IsLocked(Exception exception)
		=> exception is UnauthorizedAccessException ||
		   (exception is IOException &&
		    exception.HResult is unchecked((int)0x80070005) // access denied
			    or unchecked((int)0x80070020) // sharing violation
			    or unchecked((int)0x80070021)); // lock violation

	/// <summary>
	///     Specifies, if brittle tests should be skipped on the real file system.
	/// </summary>
	/// <param name="condition">
	///     (optional) A condition that must be <see langword="true" /> for the test to be skipped on the
	///     real file system.
	/// </param>
	public void SkipIfBrittleTestsShouldBeSkipped(bool condition = true)
	{
		if (FileSystem is RealFileSystem)
		{
#if DEBUG
			Skip.If(condition && Settings.BrittleTests != Settings.TestSettingStatus.AlwaysEnabled,
				$"Brittle tests are {Settings.BrittleTests}. You can enable them by setting the corresponding settings in Testably.Abstractions.TestHelpers.Settings.");
#else
			Skip.If(condition && Settings.BrittleTests == Settings.TestSettingStatus.AlwaysDisabled,
				$"Brittle tests are {Settings.BrittleTests}. You can enable them by setting the corresponding settings in Testably.Abstractions.TestHelpers.Settings.");
#endif
		}
	}

	/// <summary>
	///     Specifies, if long-running tests should be skipped on the real file system.
	/// </summary>
	public void SkipIfLongRunningTestsShouldBeSkipped()
	{
		if (FileSystem is RealFileSystem)
		{
#if DEBUG
			Skip.If(Settings.LongRunningTests != Settings.TestSettingStatus.AlwaysEnabled,
				$"Long-running tests are {Settings.LongRunningTests}. You can enable them by setting the corresponding settings in Testably.Abstractions.TestHelpers.Settings.");
#else
			Skip.If(Settings.LongRunningTests == Settings.TestSettingStatus.AlwaysDisabled,
				$"Long-running tests are {Settings.LongRunningTests}. You can enable them by setting the corresponding settings in Testably.Abstractions.TestHelpers.Settings.");
#endif
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_directoryCleaner.Dispose();
			if (_otherVolumeDirectory != null)
			{
				FileSystem.Directory.Delete(_otherVolumeDirectory, true);
				if (_otherVolumeRootToRemove != null &&
				    !FileSystem.Directory.EnumerateFileSystemEntries(_otherVolumeRootToRemove).Any())
				{
					FileSystem.Directory.Delete(_otherVolumeRootToRemove);
				}
			}
		}
	}
}
