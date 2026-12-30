using BenchmarkDotNet.Attributes;
using Homework1.Tasks;
using Homework1.TestCases;

namespace Homework1.Benchmarks;

public class Task25Benchmark
{
    [ParamsSource(typeof(Task25Cases), nameof(Task25Cases.Cases))]
    public Task25Cases.HeapCase Data { get; set; } = null!;

    [Benchmark]
    public bool Solve()
    {
        return Task25.Solve(Data.Values);
    }
}
