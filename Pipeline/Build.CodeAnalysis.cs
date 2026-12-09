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
