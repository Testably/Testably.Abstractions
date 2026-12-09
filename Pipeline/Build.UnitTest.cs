using Fallout.Common;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.DotNet;
using Fallout.Solutions;
using Serilog;
using System;
using System.Linq;
using static Fallout.Common.Tools.DotNet.DotNetTasks;

// ReSharper disable AllUnderscoreLocalParameterName

namespace Build;

partial class Build
{
	const int MaxRetries = 1;

	Target DotNetUnitTests => _ => _
		.Unlisted()
		.DependsOn(Compile)
		.OnlyWhenDynamic(() => BuildScope != BuildScope.CoreOnly)
		.Executes(() =>
		{
			string[] excludedFrameworks =
				EnvironmentInfo.IsWin
					? []
					: ["net48"];
			for (int retry = MaxRetries; retry >= 0; retry--)
			{
				try
				{
					DotNetTest(s => s
							.SetConfiguration(Configuration)
							.SetProcessEnvironmentVariable("DOTNET_CLI_UI_LANGUAGE", "en-US")
							.SetResultsDirectory(TestResultsDirectory)
							.CombineWith(
								UnitTestProjects,
								(settings, project) => settings
									.CombineWith(
										project.GetTargetFrameworks()?.Except(excludedFrameworks),
										(frameworkSettings, framework) => frameworkSettings
											.SetFramework(framework)
											.AddProcessAdditionalArguments(
												$"--project \"{project.Path}\" -- --report-trx --coverage --coverage-output-format cobertura ")
									)
							), completeOnFailure: true
					);
				}
				catch (Exception ex)
				{
					if (retry == 0)
					{
						Log.Error($"All {MaxRetries + 1} tries failed: {ex}");
						throw;
					}

					Log.Error($"Error during unit tests: {ex}");
					Log.Information($"Retry {MaxRetries - retry + 1} of {MaxRetries} times:");
				}
			}
		});

	/// <summary>
	///     Builds the test projects without running them, so that the code analysis also covers the test code when the
	///     unit tests are skipped.
	/// </summary>
	Target CompileTests => _ => _
		.Unlisted()
		.DependsOn(Compile)
		.OnlyWhenDynamic(() => BuildScope != BuildScope.CoreOnly)
		.Executes(() =>
		{
			foreach (Project project in UnitTestProjects)
			{
				DotNetBuild(s => s
					.SetProjectFile(project)
					.SetConfiguration(Configuration)
					.EnableNoLogo()
					.EnableNoRestore()
					.SetProcessAdditionalArguments($"/p:SolutionDir={RootDirectory}/",
						$"/p:NetCoreOnly={!EnvironmentInfo.IsWin}"));
			}
		});

	Project[] UnitTestProjects =>
	[
		Solution.Tests.Testably_Abstractions_Parity_Tests,
		Solution.Tests.Testably_Abstractions_Tests,
		Solution.Tests.Testably_Abstractions_Testing_Tests,
		Solution.Tests.Testably_Abstractions_AccessControl_Tests,
		Solution.Tests.Testably_Abstractions_Compression_Tests,
		Solution.Tests.Testably_Abstractions_MemoryMappedFiles_Tests,
	];

	Target UnitTests => _ => _
		.DependsOn(DotNetUnitTests);
}
