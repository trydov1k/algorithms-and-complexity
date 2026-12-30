using BenchmarkDotNet.Attributes;
using Homework1.Tasks;
using Homework1.TestCases;

namespace Homework1.Benchmarks;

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
