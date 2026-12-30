using NUnit.Framework;
using Homework1.Tasks;
using Homework1.TestCases;

namespace Homework1.Tests;

public class Task3Tests
{
    [TestCase("0 0", "0")] // Пустое множество
    [TestCase("0 1 20000 0", "1 20000")] // Первое пустое
    [TestCase("1 20000 0 0", "1 20000")] // Второе пустое
    [TestCase("1 3 0 2 4 0", "1 2 3 4")] // Нет общих чисел
    [TestCase("1 2 3 0 1 2 3 0", "0")] // Совпадают
    [TestCase("1 2 3 0 2 3 4 0", "1 4")] // Обычный случай
    [TestCase("20000 1 0 1 0", "20000")] // Обычный случай
    [TestCase("1 2 3 4 5 6 7 8 0 9 10 11 12 0", "1 2 3 4 5 6 7 8 9 10 11 12")] // Обычный случай
    public void Solve_ReturnsExpectedResult(string input, string expected)
    {
        var result = Task3.Solve(input);

        var actual = result.Length == 0
            ? "0"
            : string.Join(" ", result);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [TestCase(100, 100)]
    [TestCase(10, 100)]
    [TestCase(100, 1000)]
    [TestCase(1000, 1000)]
    [TestCase(1000, 10)]
    [TestCase(10000, 10000)]
    public void Solve_OnRandomSets_ReturnsExpectedResult(int leftArrayLength, int rightArrayLength)
    {
        var a = TestDataGenerator.CreateUniqueArray(leftArrayLength, seed: 42);
        var b = TestDataGenerator.CreateUniqueArray(rightArrayLength, seed: 43);

        var input = $"{string.Join(' ', a)} 0 {string.Join(' ', b)} 0";

        var expected = a.Except(b)
            .Concat(b.Except(a))
            .OrderBy(x => x)
            .ToArray();

        var actual = Task3.Solve(input);

        Assert.That(actual, Is.EqualTo(expected));
    }
}
