using Benchmark.Configs;
using Homework1.Benchmarks;
using BenchmarkDotNet.Running;
using Perfolizer.Horology;

if (args.Contains("--solve"))
{
    Homework1.Tasks.Task25.Solve();
    return;
}

BenchmarkRunner.Run<Task25Benchmark>(new MyConfig(
    timeUnit: TimeUnit.Microsecond,
    sizeUnit: null,
    hideMethods: true));
