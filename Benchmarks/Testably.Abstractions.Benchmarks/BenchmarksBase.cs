using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace Testably.Abstractions.Benchmarks;

/// <summary>
///     The method names follow <c>{Scenario}_{Library}</c>, which the benchmark comment and the docs page rely on.
///     Benchmarks that reuse a mock create it in an <c>[IterationSetup]</c> with a fixed <c>[InvocationCount]</c>, because the mock keeps a record of every call in its statistics.
/// </summary>
[Config(typeof(Config))]
[MarkdownExporterAttribute.GitHub]
[MemoryDiagnoser]
public abstract class BenchmarksBase
{
	private sealed class Config : ManualConfig
	{
		public Config()
		{
			AddJob(Job.MediumRun
				.WithLaunchCount(1)
				.WithToolchain(InProcessEmitToolchain.Instance)
				.WithId("InProcess"));
		}
	}
}
