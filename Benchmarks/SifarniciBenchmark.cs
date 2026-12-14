using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Validators;
using Infrastructure;
using Infrastructure.Repositories;

namespace Benchmarks
{
    [MemoryDiagnoser]
    public class SifarniciBenchmark
    {
        [Benchmark(Baseline = true)]
        public async Task<SifarniciZaFakturuDto> EfInclude()
        {
            using var context = new FakturisanjeContext();
            var repository = new SifarniciEfIncludeRepository(context);
            var rezultat = await repository.GetSviSifarniciAsync(CancellationToken.None);
            return rezultat;
        }
        [Benchmark]
        public async Task<SifarniciZaFakturuDto> EfSelect()
        {
            using var context = new FakturisanjeContext();
            var repository = new SifarniciRepository(context);
            var rezultat = await repository.GetSviSifarniciAsync(CancellationToken.None);
            return rezultat;
        }
        [Benchmark]
        public async Task<SifarniciZaFakturuDto> Dapper()
        {
            var repository = new SifarniciDapperRepository();
            var rezultat = await repository.GetSviSifarniciAsync(CancellationToken.None);
            return rezultat;
        }
    }
}
