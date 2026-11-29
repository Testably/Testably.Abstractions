using System.IO;
using Testably.Abstractions.Testing.Helpers;

namespace Testably.Abstractions.Testing.Tests.Helpers;

public class FilePlatformIndependenceExtensionsTests
{
	[Test]
	public async Task NormalizePath_Null_ShouldReturnNull()
	{
		string? path = null;

		path = path!.NormalizePath(new MockFileSystem());

		await That(path).IsNull();
	}

	[Test]
	[AutoArguments]
	public async Task NormalizePath_Unix_RootedPath_ShouldRemoveDriveInfo(string part1)
	{
		Skip.If(Test.RunsOnWindows);

		MockFileSystem fileSystem = new();

		string path = fileSystem.GetDefaultDrive().Name.Replace('\\', '/') + part1;
		string expectedPath = part1.PrefixRoot(fileSystem);
		path = path.NormalizePath(fileSystem);

		await That(path).IsEqualTo(expectedPath);
	}

#if CAN_SIMULATE_OTHER_OS
	[Test]
	[Arguments("C:/foo", "/foo")]
	[Arguments("z:", "")]
	[Arguments("C:/foo\n", "/foo\n")]
	[Arguments("C:/foo\nbar", "C:/foo\nbar")]
	[Arguments("1:/foo", "1:/foo")]
	[Arguments("ä:/foo", "ä:/foo")]
	[Arguments("C/foo", "C/foo")]
	[Arguments("C", "C")]
	public async Task NormalizePath_Unix_ShouldOnlyRemoveLeadingDriveLetter(string path,
		string expectedPath)
	{
		MockFileSystem fileSystem = new(o => o.SimulatingOperatingSystem(SimulationMode.Linux));

		string result = path.NormalizePath(fileSystem);

		await That(result).IsEqualTo(expectedPath);
	}
#endif

	[Test]
	[AutoArguments]
	public async Task NormalizePath_Unix_ShouldReplaceAltDirectorySeparatorChar(
		string part1, string part2)
	{
		Skip.If(Test.RunsOnWindows);

		char[] separatorChars =
		[
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar,
		];
		foreach (char separatorChar in separatorChars)
		{
			string path = part1 + separatorChar + part2;
			string expectedPath = part1 + Path.DirectorySeparatorChar + part2;
			path = path.NormalizePath(new MockFileSystem());

			await That(path).IsEqualTo(expectedPath);
		}
	}

	[Test]
	[AutoArguments]
	public async Task NormalizePath_Windows_ShouldAlsoKeepAltDirectorySeparatorChar(
		string part1, string part2)
	{
		Skip.IfNot(Test.RunsOnWindows);

		char[] separatorChars =
		[
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar,
		];
		foreach (char separatorChar in separatorChars)
		{
			string path = part1 + separatorChar + part2;
			path = path.NormalizePath(new MockFileSystem());

			await That(path).IsEqualTo(path);
		}
	}

	[Test]
	public async Task PrefixRoot_Null_ShouldReturnNull()
	{
		string? path = null;

		string result = path!.PrefixRoot(new MockFileSystem());

		await That(result).IsNull();
	}

	[Test]
	[AutoArguments]
	public async Task PrefixRoot_RootedPath_ShouldReturnPath(string path)
	{
		path = path.PrefixRoot(new MockFileSystem());

		string result = path.PrefixRoot(new MockFileSystem());

		await That(result).IsEqualTo(path);
	}

	[Test]
	[AutoArguments]
	public async Task PrefixRoot_UnRootedPath_ShouldPrefixRoot(string path)
	{
		string result = path.PrefixRoot(new MockFileSystem());

		await That(result).IsNotEqualTo(path);
		await That(result).EndsWith(path);
	}
}
