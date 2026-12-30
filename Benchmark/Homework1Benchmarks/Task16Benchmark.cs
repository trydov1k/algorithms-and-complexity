using BenchmarkDotNet.Attributes;
using Homework1;
using Homework1.TestCases;

namespace Benchmark.Homework1Benchmarks;

public class Task16Benchmark
{
    [ParamsSource(typeof(Task16Cases), nameof(Task16Cases.BenchmarkCases))]
    public Task16Cases.SequenceCase Data { get; set; } = null!;

    [Benchmark]
    public uint Solve()
    {
        return Task16.Solve(
            Data.N,
            Data.K,
            Data.M,
            Data.L);
    }
}