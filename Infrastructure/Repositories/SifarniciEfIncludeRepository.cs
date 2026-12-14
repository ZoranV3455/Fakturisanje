using Application.Dtos;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class SifarniciEfIncludeRepository: ISifarniciRepository
    {
        private readonly FakturisanjeContext context;

        public SifarniciEfIncludeRepository(FakturisanjeContext context)
        {
            this.context = context;
        }

        public async Task<List<SifarnikDto>> GetValuteAsync(CancellationToken cancellationToken)
        {
            var valute = await context.Valute.ToListAsync(cancellationToken);
            var rezultat = valute.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList();
            return rezultat;
        }

        public async Task<SifarniciZaFakturuDto> GetSviSifarniciAsync(CancellationToken cancellationToken)
        {
            var drzave = await context.Drzave.ToListAsync(cancellationToken);
            var opstine = await context.Opstine.Include(o => o.Drzava).ToListAsync(cancellationToken);
            var valute = await context.Valute.ToListAsync(cancellationToken);
            var naciniPlacanja = await context.NaciniPlacanja.ToListAsync(cancellationToken);
            var vrsteDokumenta = await context.VrsteDokumenta.ToListAsync(cancellationToken);
            var magacini = await context.Magacini.ToListAsync(cancellationToken);
            var jediniceMere = await context.JediniceMere.ToListAsync(cancellationToken);
            var poreskeStope = await context.PoreskeStope.ToListAsync(cancellationToken);

            return new SifarniciZaFakturuDto(
                drzave.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList(),
                opstine.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList(),
                valute.Select(x=> new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList(),
                naciniPlacanja.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList(),
                vrsteDokumenta.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList(),
                magacini.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList(),
                jediniceMere.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList(),
                poreskeStope.Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToList()
                );
        }
    }
}
