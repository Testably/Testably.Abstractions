using System;
using System.Diagnostics.CodeAnalysis;

namespace Testably.Abstractions.Testing.Helpers;

/// <summary>
///     Provides extension methods to simplify writing platform independent tests.
/// </summary>
internal static class FilePlatformIndependenceExtensions
{
	/// <summary>
	///     Normalizes the given path so that it works on all platforms.
	/// </summary>
	[return: NotNullIfNotNull("path")]
	public static string? NormalizePath(this string? path, MockFileSystem fileSystem)
	{
		if (path == null)
		{
			return null;
		}

		if (fileSystem.Execute.IsWindows)
		{
			return path
				.Replace(fileSystem.Execute.Path.AltDirectorySeparatorChar,
					fileSystem.Execute.Path.DirectorySeparatorChar);
		}

		return RemoveDriveLetter(path)
			.Replace(fileSystem.Execute.Path.AltDirectorySeparatorChar,
				fileSystem.Execute.Path.DirectorySeparatorChar);
	}

	/// <summary>
	///     Removes a leading drive letter (e.g. <c>C:</c>), with the same semantics as the regex <c>^[a-zA-Z]:(?&lt;path&gt;.*)$</c>.
	/// </summary>
	private static string RemoveDriveLetter(string path)
	{
		if (path.Length < 2 || path[1] != ':' || !IsAsciiLetter(path[0]))
		{
			return path;
		}

		// `.` does not match a newline, but `$` also matches before a final newline.
		int newLineIndex = path.IndexOf("\n", 2, StringComparison.Ordinal);
		if (newLineIndex >= 0 && newLineIndex != path.Length - 1)
		{
			return path;
		}

		return path.Substring(2);
	}

	private static bool IsAsciiLetter(char c)
		=> c is >= 'a' and <= 'z' or >= 'A' and <= 'Z';

	/// <summary>
	///     Normalizes the given path so that it works on all platforms.
	/// </summary>
	[return: NotNullIfNotNull("path")]
	public static string? PrefixRoot(this string? path, MockFileSystem fileSystem,
		char driveLetter = 'C')
	{
		if (path == null)
		{
			return path;
		}

		if (fileSystem.Execute.Path.IsPathRooted(path))
		{
			return path;
		}

		if (fileSystem.Execute.IsWindows)
		{
			return driveLetter + ":\\" + path;
		}

		return "/" + path;
	}
}
