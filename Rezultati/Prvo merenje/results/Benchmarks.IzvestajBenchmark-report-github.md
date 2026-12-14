```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
AMD Ryzen 5 7530U with Radeon Graphics 2.00GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method    | Mean      | Error    | StdDev    | Median    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated | Alloc Ratio |
|---------- |----------:|---------:|----------:|----------:|------:|--------:|----------:|----------:|----------:|----------:|------------:|
| EfInclude | 353.99 ms | 6.878 ms | 10.082 ms | 357.32 ms |  1.00 |    0.04 | 7000.0000 | 3000.0000 | 1000.0000 |   57.2 MB |        1.00 |
| EfSelect  |  63.13 ms | 1.746 ms |  4.896 ms |  61.63 ms |  0.18 |    0.01 | 1000.0000 |         - |         - |   12.4 MB |        0.22 |
| Dapper    |  46.88 ms | 3.099 ms |  8.110 ms |  43.02 ms |  0.13 |    0.02 |  666.6667 |  333.3333 |         - |   6.96 MB |        0.12 |
