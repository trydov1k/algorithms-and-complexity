using BenchmarkDotNet.Attributes;
using Homework1.Tasks;
using Homework1.TestCases;

namespace Homework1.Benchmarks;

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
