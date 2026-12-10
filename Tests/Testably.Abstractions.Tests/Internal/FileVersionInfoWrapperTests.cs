namespace Testably.Abstractions.Tests.Internal;

public class FileVersionInfoWrapperTests
{
	[Test]
	public async Task FromFileVersionInfo_Null_ShouldReturnNull()
	{
		RealFileSystem fileSystem = new();

		FileVersionInfoWrapper? result = FileVersionInfoWrapper
			.FromFileVersionInfo(null, fileSystem);

		await That(result).IsNull();
	}

	[Test]
	public async Task GetVersionInfo_ShouldForwardAllPropertiesOfTheWrappedInstance()
	{
		RealFileSystem fileSystem = new();
		string path = typeof(RealFileSystem).Assembly.Location;
		System.Diagnostics.FileVersionInfo expected =
			System.Diagnostics.FileVersionInfo.GetVersionInfo(path);

		IFileVersionInfo result = fileSystem.FileVersionInfo.GetVersionInfo(path);

		await That(result.Comments).IsEqualTo(expected.Comments);
		await That(result.CompanyName).IsEqualTo(expected.CompanyName);
		await That(result.FileBuildPart).IsEqualTo(expected.FileBuildPart);
		await That(result.FileDescription).IsEqualTo(expected.FileDescription);
		await That(result.FileMajorPart).IsEqualTo(expected.FileMajorPart);
		await That(result.FileMinorPart).IsEqualTo(expected.FileMinorPart);
		await That(result.FileName).IsEqualTo(expected.FileName);
		await That(result.FilePrivatePart).IsEqualTo(expected.FilePrivatePart);
		await That(result.FileVersion).IsEqualTo(expected.FileVersion);
		await That(result.InternalName).IsEqualTo(expected.InternalName);
		await That(result.IsDebug).IsEqualTo(expected.IsDebug);
		await That(result.IsPatched).IsEqualTo(expected.IsPatched);
		await That(result.IsPreRelease).IsEqualTo(expected.IsPreRelease);
		await That(result.IsPrivateBuild).IsEqualTo(expected.IsPrivateBuild);
		await That(result.IsSpecialBuild).IsEqualTo(expected.IsSpecialBuild);
		await That(result.Language).IsEqualTo(expected.Language);
		await That(result.LegalCopyright).IsEqualTo(expected.LegalCopyright);
		await That(result.LegalTrademarks).IsEqualTo(expected.LegalTrademarks);
		await That(result.OriginalFilename).IsEqualTo(expected.OriginalFilename);
		await That(result.PrivateBuild).IsEqualTo(expected.PrivateBuild);
		await That(result.ProductBuildPart).IsEqualTo(expected.ProductBuildPart);
		await That(result.ProductMajorPart).IsEqualTo(expected.ProductMajorPart);
		await That(result.ProductMinorPart).IsEqualTo(expected.ProductMinorPart);
		await That(result.ProductName).IsEqualTo(expected.ProductName);
		await That(result.ProductPrivatePart).IsEqualTo(expected.ProductPrivatePart);
		await That(result.ProductVersion).IsEqualTo(expected.ProductVersion);
		await That(result.SpecialBuild).IsEqualTo(expected.SpecialBuild);
	}
}
