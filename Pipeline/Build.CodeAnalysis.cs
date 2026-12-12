using Fallout.Common;
using Fallout.Common.Tools.SonarScanner;

// ReSharper disable AllUnderscoreLocalParameterName

namespace Build;

partial class Build
{
	[Parameter("The key to push to sonarcloud")] [Secret] readonly string? SonarToken;

	Target CodeAnalysisBegin => _ => _
		.Unlisted()
		.Before(Compile)
		.Before(CompileTests)
		.Before(CodeCoverage)
		.OnlyWhenDynamic(() => BuildScope == BuildScope.Default)
		.Executes(() =>
		{
			SonarScannerTasks.SonarScannerBegin(s => s
				.SetOrganization("testably")
				.SetProjectKey("Testably_Testably.Abstractions")
				.AddVSTestReports(TestResultsDirectory / "*.trx")
				.AddGenericCoveragePaths(TestResultsDirectory / "reports" / "SonarQube.xml")
				// Sonar counts default parameter values that reference a member as executable lines, but interfaces
				// produce no code that a test could cover. Polyfills only replace framework APIs on older targets.
				.AddCoverageExclusions(
					".github/**",
					"Source/**/Polyfills/**",
					"Source/Testably.Abstractions.FileSystem.Interface/IFile.cs",
					"Source/Testably.Abstractions.Testing/RandomSystem/IRandomProvider.cs",
					"Source/Testably.Abstractions.Testing/Storage/IStorage.cs",
					"Source/Testably.Abstractions.Testing/Storage/IStorageDrive.cs")
				.SetPullRequestOrBranchName(GitHubActions, BranchName)
				.SetVersion(SemVer)
				.SetQualityGateWait(GitHubActions?.IsPullRequest == true)
				.SetToken(SonarToken));
		});

	Target CodeAnalysisEnd => _ => _
		.Unlisted()
		.DependsOn(Compile)
		.DependsOn(CompileTests)
		.DependsOn(CodeCoverage)
		.OnlyWhenDynamic(() => IsServerBuild && BuildScope == BuildScope.Default)
		.Executes(() =>
		{
			SonarScannerTasks.SonarScannerEnd(s => s
				.SetToken(SonarToken));
		});

	// ReSharper disable once UnusedMember.Local
	Target CodeAnalysis => _ => _
		.DependsOn(CodeAnalysisBegin)
		.DependsOn(CodeAnalysisEnd);
}
