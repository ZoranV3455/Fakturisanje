```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
AMD Ryzen 5 7530U with Radeon Graphics 2.00GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method    | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0    | Allocated | Alloc Ratio |
|---------- |---------:|----------:|----------:|------:|--------:|--------:|----------:|------------:|
| EfInclude | 2.371 ms | 0.0474 ms | 0.1171 ms |  1.00 |    0.07 | 15.6250 | 168.44 KB |        1.00 |
| EfSelect  | 2.204 ms | 0.0440 ms | 0.0909 ms |  0.93 |    0.06 | 15.6250 | 181.09 KB |        1.08 |
| Dapper    | 1.503 ms | 0.0285 ms | 0.0665 ms |  0.64 |    0.04 |  3.9063 |  39.14 KB |        0.23 |
