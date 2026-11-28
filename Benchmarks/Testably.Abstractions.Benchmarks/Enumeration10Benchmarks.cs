using BenchmarkDotNet.Attributes;

namespace Testably.Abstractions.Benchmarks;

[InvocationCount(16384)]
public class Enumeration10Benchmarks : EnumerationBenchmarks
{
	[Params(10)] public override int N { get; set; }
}
