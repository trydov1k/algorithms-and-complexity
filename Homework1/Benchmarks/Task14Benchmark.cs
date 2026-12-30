using BenchmarkDotNet.Attributes;
using Homework1.Tasks;
using Homework1.TestCases;

namespace Homework1.Benchmarks;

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
