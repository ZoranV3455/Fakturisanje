```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
AMD Ryzen 5 7530U with Radeon Graphics 2.00GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method    | Mean      | Error    | StdDev    | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated | Alloc Ratio |
|---------- |----------:|---------:|----------:|------:|--------:|----------:|----------:|----------:|----------:|------------:|
| EfInclude | 296.49 ms | 5.883 ms | 12.150 ms |  1.00 |    0.06 | 7000.0000 | 3000.0000 | 1000.0000 |   57.2 MB |        1.00 |
| EfSelect  |  48.45 ms | 0.968 ms |  2.185 ms |  0.16 |    0.01 | 1500.0000 |  500.0000 |         - |   12.4 MB |        0.22 |
| Dapper    |  33.88 ms | 0.547 ms |  0.630 ms |  0.11 |    0.01 |         - |         - |         - |   6.96 MB |        0.12 |
