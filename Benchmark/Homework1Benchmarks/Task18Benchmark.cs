using BenchmarkDotNet.Attributes;
using Homework1;
using Homework1.TestCases;

namespace Benchmark.Homework1Benchmarks;

public class Task18Benchmark
{
    [ParamsSource(typeof(Task18Cases), nameof(Task18Cases.Cases))]
    public Task18Cases.VisitCase Data { get; set; } = null!;

    [Benchmark]
    public int Solve()
    {
        return Task18.Solve(Data.Visits);
    }
}