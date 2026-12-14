```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
AMD Ryzen 5 7530U with Radeon Graphics 2.00GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method    | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0    | Allocated | Alloc Ratio |
|---------- |---------:|----------:|----------:|------:|--------:|--------:|----------:|------------:|
| EfInclude | 2.245 ms | 0.0445 ms | 0.0803 ms |  1.00 |    0.05 | 19.5313 | 168.42 KB |        1.00 |
| EfSelect  | 2.323 ms | 0.0442 ms | 0.0526 ms |  1.04 |    0.05 | 19.5313 |  180.4 KB |        1.07 |
| Dapper    | 1.497 ms | 0.0609 ms | 0.1797 ms |  0.67 |    0.08 |  3.9063 |  39.14 KB |        0.23 |
