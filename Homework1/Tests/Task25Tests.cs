using FluentAssertions;
using Homework1.Tasks;
using Homework1.TestCases;
using NUnit.Framework;

namespace Homework1.Tests;

public class Task25Tests
{
    [TestCaseSource(typeof(Task25Cases), nameof(Task25Cases.Cases))]
    public void Solve_ReturnsWhetherArrayIsHeap(Task25Cases.HeapCase data)
    {
        var result = Task25.Solve(data.Values);

        result.Should().Be(data.Expected);
    }
}
