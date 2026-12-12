using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.ReportGenerator;
using System;
using System.IO;
using System.Xml.Linq;
using static Fallout.Common.Tools.ReportGenerator.ReportGeneratorTasks;

// ReSharper disable AllUnderscoreLocalParameterName

namespace Build;

partial class Build
{
	Target CodeCoverage => _ => _
		.DependsOn(UnitTests)
		.OnlyWhenDynamic(() => BuildScope != BuildScope.CoreOnly)
		.Executes(() =>
		{
			ImportCoverageReports();
			ReportGenerator(s => s
				.SetProcessToolPath(NuGetToolPathResolver.GetPackageExecutable("ReportGenerator", "ReportGenerator.dll",
					framework: "net10.0"))
				.SetTargetDirectory(TestResultsDirectory / "reports")
				.AddReports(TestResultsDirectory / "**/*.cobertura.xml")
				// The generic format of Sonar lists the lines per file. A format that lists them per method leaves out the
				// lines of a lambda in a generic class, because ReportGenerator keeps them in a class without methods.
				.AddReportTypes(ReportTypes.SonarQube)
				.AddFileFilters("-*.g.cs")
				.SetAssemblyFilters("+Testably*"));
			ExportCoverageReports();
		});

	/// <summary>
	///     The coverage reports of this run with source paths relative to the repository, so that a job on another
	///     operating system can merge them into its own.
	/// </summary>
	AbsolutePath CoverageExportDirectory => TestResultsDirectory / "Coverage";

	/// <summary>
	///     The exported coverage reports and the test results of other jobs. It lies outside of the directories that
	///     <see cref="Clean" /> empties, because the workflow downloads them before the build starts.
	/// </summary>
	AbsolutePath CoverageImportDirectory => RootDirectory / "ImportedCoverage";

	void ExportCoverageReports()
	{
		string root = RootDirectory + Path.DirectorySeparatorChar;
		CoverageExportDirectory.CreateOrCleanDirectory();
		foreach (string file in Directory.GetFiles(TestResultsDirectory, "*.cobertura.xml",
			         SearchOption.AllDirectories))
		{
			RewriteSourcePaths(file, CoverageExportDirectory / FlatFileName(TestResultsDirectory, file), path
				=> path.StartsWith(root, StringComparison.OrdinalIgnoreCase)
					? path.Substring(root.Length).Replace('\\', '/')
					: path);
		}
	}

	void ImportCoverageReports()
	{
		if (!Directory.Exists(CoverageImportDirectory))
		{
			return;
		}

		AbsolutePath target = TestResultsDirectory / "ImportedCoverage";
		target.CreateOrCleanDirectory();
		foreach (string file in Directory.GetFiles(CoverageImportDirectory, "*.cobertura.xml",
			         SearchOption.AllDirectories))
		{
			RewriteSourcePaths(file, target / FlatFileName(CoverageImportDirectory, file), path
				=> IsRepositoryPath(path) ? RootDirectory / path : path);
		}

		foreach (string file in Directory.GetFiles(CoverageImportDirectory, "*.trx", SearchOption.AllDirectories))
		{
			File.Copy(file, TestResultsDirectory / Path.GetFileName(file), true);
		}
	}

	/// <summary>
	///     The path of the <paramref name="file" /> relative to the <paramref name="directory" /> as a single file name,
	///     because the runs and the operating systems write reports with the same name into different directories.
	/// </summary>
	static string FlatFileName(AbsolutePath directory, string file)
		=> Path.GetRelativePath(directory, file).Replace(Path.DirectorySeparatorChar, '_');

	/// <summary>
	///     Whether the <paramref name="path" /> is relative to the repository. A path that was absolute on another
	///     operating system is not rooted on this one, so <see cref="Path.IsPathRooted(string)" /> cannot tell.
	/// </summary>
	static bool IsRepositoryPath(string path)
		=> path.Length > 1 && path[0] != '/' && path[0] != '\\' && path[1] != ':';

	static void RewriteSourcePaths(string source, string target, Func<string, string> rewrite)
	{
		XDocument document = XDocument.Load(source);
		foreach (XAttribute filename in document.Descendants("class").Attributes("filename"))
		{
			filename.Value = rewrite(filename.Value);
		}

		document.Save(target);
	}
}
