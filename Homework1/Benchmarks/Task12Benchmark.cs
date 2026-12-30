using Algorithms.Algorithms.Sorters;
using BenchmarkDotNet.Attributes;
using Homework1.Tasks;
using Homework1.TestCases;

namespace Homework1.Benchmarks;

public class Task12Benchmark
{
    private Task12.Participant[] participants;

    [ParamsSource(typeof(Task12Cases), nameof(Task12Cases.Cases))]
    public Task12Cases.ParticipantCase Data { get; set; } = null!;

    [IterationSetup]
    public void Setup()
    {
        participants = Data.Participants.ToArray();
    }

    [Benchmark]
    public void Solve()
    {
        Sorters.QuickSortInPlace(participants);
    }
}
