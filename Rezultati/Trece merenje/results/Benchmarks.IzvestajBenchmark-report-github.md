```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
AMD Ryzen 5 7530U with Radeon Graphics 2.00GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method    | Mean      | Error    | StdDev   | Ratio | Gen0      | Gen1      | Gen2     | Allocated | Alloc Ratio |
|---------- |----------:|---------:|---------:|------:|----------:|----------:|---------:|----------:|------------:|
| EfInclude | 246.49 ms | 2.902 ms | 2.573 ms |  1.00 | 6000.0000 | 2000.0000 |        - |  57.19 MB |        1.00 |
| EfSelect  |  66.59 ms | 1.326 ms | 2.322 ms |  0.27 | 1750.0000 | 1125.0000 | 375.0000 |   12.4 MB |        0.22 |
| Dapper    |  39.06 ms | 0.760 ms | 0.746 ms |  0.16 | 1000.0000 |  923.0769 | 384.6154 |   6.96 MB |        0.12 |
