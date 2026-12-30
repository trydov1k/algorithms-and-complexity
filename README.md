# Algorithms and Complexity Analysis

**English** · [Русский](README.ru.md)

This repository collects my C# implementations of algorithms and data structures and 29 exercises from three assignments for the Algorithms and Complexity Analysis course. It includes tests for correctness and BenchmarkDotNet benchmarks for measuring runtime.

## One example from each assignment

| Assignment | Problem | Explore |
| --- | --- | --- |
| [№ 1 · 9 tasks](Homework1/) | [Check whether an array represents a binary min-heap](Homework1/Tasks/Task25.cs) | [Tests](Homework1/Tests/Task25Tests.cs) · [Benchmark](Homework1/Benchmarks/Task25Benchmark.cs) · [Report (RU, DOCX)](docs/Homework1.docx) |
| [№ 2 · 10 tasks](Homework2/) | [Merge pairs of capital amounts using a priority queue](Homework2/Tasks/Task2.cs) | [Tests](Homework2/Tests/Task2Tests.cs) · [Benchmark](Homework2/Benchmarks/Task2Benchmark.cs) · [Report (RU, DOCX)](docs/Homework2.docx) |
| [№ 3 · 10 tasks](Homework3/) | [Use topological sorting to place parents before their children](Homework3/Tasks/Task32.cs) | [Tests](Homework3/Tests/Task32Tests.cs) · [Benchmark](Homework3/Benchmarks/Task32Benchmark.cs) · [Report (RU, DOCX)](docs/Homework3.docx) |

Each assignment has four folders. [Tasks](Homework1/Tasks) contains solutions, [TestCases](Homework1/TestCases) supplies inputs, [Tests](Homework1/Tests) checks results and [Benchmarks](Homework1/Benchmarks) measures performance.

### Why checking a heap takes O(n) time

For `[1, 3, 2, 7, 5]`, only two parents need checking. The root `1` is no greater than its children `3` and `2`, and `3` is no greater than `7` and `5`. The remaining elements are leaves. Replace `5` with `2` and the check stops at `3 > 2`.

The [array overload of Solve](Homework1/Tasks/Task25.cs) compares each parent with at most two children. In the worst case it visits every parent, taking **O(n)** time and **O(1)** extra space.

## C# implementations

- **Sorting** — [MergeSort](Algorithms/Algorithms/Sorters/MergeSort.cs) · [QuickSortInPlace](Algorithms/Algorithms/Sorters/QuickSortInPlace.cs) · [HeapSort](Algorithms/Algorithms/Sorters/HeapSort.cs) · [CountingSort](Algorithms/Algorithms/Sorters/CountingSort.cs) · [RadixSort](Algorithms/Algorithms/Sorters/RadixSort.cs)
- **Stack and queues** — [Stack](Algorithms/Structures/Stack.cs) · [Queue](Algorithms/Structures/Queue.cs) · [PriorityQueue](Algorithms/Structures/PriorityQueue.cs)
- **Search tree and heap** — [Bst](Algorithms/Structures/Bst.cs) · [BinaryHeap](Algorithms/Structures/BinaryHeap.cs)
- **Hashing** — [HashSet](Algorithms/Structures/HashSet.cs) · [HashTableChaining](Algorithms/Structures/HashTableChaining.cs)
- **Graphs** — [BFS, DFS and adjacency matrix](Algorithms/Structures/Graph.cs)

## Build and test

Install the .NET 10 SDK and run these commands from the repository root.

```sh
dotnet build AlgorithmsAndComplexity.sln
dotnet test AlgorithmsAndComplexity.sln
```

## Benchmarks

To benchmark task 25 from the first assignment, run

```sh
dotnet run -c Release --project Homework1
```

Each project selects a benchmark class with `BenchmarkRunner.Run<T>()`. To measure a different task, change the type argument in the corresponding entry point.

[Homework1/Program.cs](Homework1/Program.cs) · [Homework2/Program.cs](Homework2/Program.cs) · [Homework3/Program.cs](Homework3/Program.cs)

Run tests for the first assignment with `dotnet test Homework1`. The standalone [Benchmark](Benchmark/) project runs sorting benchmarks.
