```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
AMD Ryzen 5 7530U with Radeon Graphics 2.00GHz, 1 CPU, 12 logical and 6 physical cores
.NET SDK 11.0.101
  [Host]     : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3


```
| Method    | Mean     | Error     | StdDev    | Ratio | RatioSD | Gen0    | Allocated | Alloc Ratio |
|---------- |---------:|----------:|----------:|------:|--------:|--------:|----------:|------------:|
| EfInclude | 2.501 ms | 0.0797 ms | 0.2337 ms |  1.01 |    0.13 | 15.6250 | 168.48 KB |        1.00 |
| EfSelect  | 2.112 ms | 0.0420 ms | 0.1176 ms |  0.85 |    0.09 | 19.5313 | 180.59 KB |        1.07 |
| Dapper    | 1.517 ms | 0.0420 ms | 0.1213 ms |  0.61 |    0.07 |  3.9063 |  39.15 KB |        0.23 |
