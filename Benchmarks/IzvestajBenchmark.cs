using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using BenchmarkDotNet.Attributes;
using Infrastructure;
using Infrastructure.Repositories;


namespace Benchmarks
{
    [MemoryDiagnoser]
    public class IzvestajBenchmark
    {
        private readonly DateTime od = new DateTime(2026, 1, 1);
        private readonly DateTime doDatuma = new DateTime(2026, 12, 31);

        [Benchmark(Baseline = true)]
        public async Task<List<IzvestajStavkaDto>> EfInclude()
        {
            using var context = new FakturisanjeContext();
            var repository = new IzvestajEfIncludeRepository(context);
            var rezultat = await repository.GetIzvestajAsync(od, doDatuma, CancellationToken.None);
            return rezultat;

        }
        [Benchmark]
        public async Task<List<IzvestajStavkaDto>> EfSelect()
        {
            using var context = new FakturisanjeContext();
            var repository = new IzvestajEfSelectRepository(context);
            var rezultat = await repository.GetIzvestajAsync(od, doDatuma, CancellationToken.None);
            return rezultat;
        }

        [Benchmark]
        public async Task<List<IzvestajStavkaDto>> Dapper()
        {
            var repository = new IzvestajDapperRepository();
            var rezultat = await repository.GetIzvestajAsync(od, doDatuma, CancellationToken.None);
            return rezultat;
        }
    }
}
