using BenchmarkDotNet.Attributes;
using Homework1;
using Homework1.TestCases;

namespace Benchmark.Homework1Benchmarks;

public class Task14Benchmark
{
    private Task14.Entry[] _entries;

    [ParamsSource(typeof(Task14Cases), nameof(Task14Cases.Cases))]
    public Task14Cases.EntryCase Data { get; set; } = null!;

    [IterationSetup]
    public void Setup()
    {
        _entries = Data.Entries.ToArray();
    }

    [Benchmark]
    public void Solve()
    {
        Task14.Sort(_entries);
    }
}