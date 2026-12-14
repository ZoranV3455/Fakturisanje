using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Microsoft.EntityFrameworkCore;
using Application.Dtos;
namespace Infrastructure.Repositories
{
    public class FakturaRepository: IFakturaRepository
    {
        private readonly FakturisanjeContext context;
        public FakturaRepository(FakturisanjeContext context)
        {
            this.context = context;
        }
        public void Add(Faktura faktura) {
            context.Fakture.Add(faktura);
        }
        
        public async Task<bool> KupacPostojiAsync( int kupacId, CancellationToken cancellationToken)
        {
            var postoji = await context.Kupci.AnyAsync(k => k.Id == kupacId, cancellationToken);
            return postoji;
        }

        public async Task<bool> ArtikliPostojeAsync(List<int> artikalIds, CancellationToken cancellationToken)
        {
            var brojPronadjenih = await context.Artikli.CountAsync(a => artikalIds.Contains(a.Id), cancellationToken);
            return brojPronadjenih == artikalIds.Count;

        }

        public async Task<FakturaDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var faktura = await context.Fakture
       .AsNoTracking()
       .Where(f => f.Id == id)
       .Select(f => new FakturaDto(
           f.Id,
           f.BrojFakture,
           f.Datum,
           f.Kupac.Naziv,
           f.Valuta.Oznaka,
           f.NacinPlacanja.Naziv,
           f.VrstaDokumenta.Naziv,
           f.Magacin.Naziv,
           f.Stavke.Select(s => new FakturaStavkaDto(
               s.Artikal.Naziv,
               s.Artikal.JedinicaMere.Oznaka,
               s.Kolicina,
               s.CenaPoJedinici,
               s.PoreskaStopa.Procenat)).ToList()))
       .FirstOrDefaultAsync(cancellationToken);

            return faktura;
        }
    }
}
