using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace Testably.Abstractions.TestHelpers;

/// <summary>
///     Finds a writable location of the real file system on another volume than the temporary directory, so that tests
///     can move files and directories between volumes.
/// </summary>
internal static class OtherVolume
{
	private static readonly Lazy<string?> RootLazy = new(FindRoot);

	/// <summary>
	///     The location on another volume, or <see langword="null" /> when there is none.
	/// </summary>
	public static string? Root => RootLazy.Value;

	private static string? FindRoot()
	{
		DriveInfo[] drives = DriveInfo.GetDrives();
		string? tempVolume = VolumeOf(Path.GetTempPath(), drives);

		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			const string sharedMemory = "/dev/shm";

			return Directory.Exists(sharedMemory)
			       && VolumeOf(sharedMemory, drives) is { } sharedMemoryVolume
			       && !string.Equals(
				       sharedMemoryVolume, tempVolume, StringComparison.OrdinalIgnoreCase
			       )
				? sharedMemory
				: null;
		}

		// Probing writes into the root of other drives, so Settings.OtherVolumeTests only allows it outside DEBUG mode,
		// the configuration of the CI runners.
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return drives.Where(d => d is { DriveType: DriveType.Fixed, IsReady: true })
				.Select(d => d.RootDirectory.FullName)
				.Where(r => !string.Equals(r, tempVolume, StringComparison.OrdinalIgnoreCase))
				.FirstOrDefault(IsWritable);
		}

		return null;
	}

	private static bool IsWritable(string root)
	{
		string probe = Path.Combine(root, "Testably-" + Guid.NewGuid().ToString("N"));

		try
		{
			Directory.CreateDirectory(probe);
			Directory.Delete(probe);

			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string? VolumeOf(string path, DriveInfo[] drives)
	{
		string fullPath = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar)
		                  + Path.DirectorySeparatorChar;

		StringComparison comparison = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
			? StringComparison.OrdinalIgnoreCase
			: StringComparison.Ordinal;

		return drives
			.Select(d => d.RootDirectory.FullName.TrimEnd(Path.DirectorySeparatorChar)
			             + Path.DirectorySeparatorChar
			).Where(r => fullPath.StartsWith(r, comparison)).OrderByDescending(r => r.Length)
			.FirstOrDefault();
	}
}
