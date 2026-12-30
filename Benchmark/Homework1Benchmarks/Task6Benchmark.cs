using BenchmarkDotNet.Attributes;
using Homework1;
using Homework1.TestCases;

namespace Benchmark.Homework1Benchmarks;

public class Task6Benchmark
{
    [ParamsSource(typeof(Task6Cases), nameof(Task6Cases.Cases))]
    public PolynomialCase Data { get; set; } = null!;

    [Benchmark]
    public int[] Solve()
    {
        return Task6.Solve(
            Data.Coefficients,
            Data.Values,
            Data.Mod).ToArray();
    }
}