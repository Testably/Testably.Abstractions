using BenchmarkDotNet.Attributes;

namespace Testably.Abstractions.Benchmarks;

[InvocationCount(512)]
public class Enumeration1000Benchmarks : EnumerationBenchmarks
{
	[Params(1000)] public override int N { get; set; }
}
