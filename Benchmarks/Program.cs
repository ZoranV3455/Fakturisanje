using BenchmarkDotNet.Running;
using Benchmarks;

BenchmarkRunner.Run<SifarniciBenchmark>();
BenchmarkRunner.Run<IzvestajBenchmark>();