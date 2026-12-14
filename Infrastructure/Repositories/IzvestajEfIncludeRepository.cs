using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;



namespace Infrastructure.Repositories
{
    public class IzvestajEfIncludeRepository : IIzvestajRepository
    {
        private readonly FakturisanjeContext context;

        public IzvestajEfIncludeRepository(FakturisanjeContext context)
        {
            this.context = context;
        }
        public async Task<List<IzvestajStavkaDto>> GetIzvestajAsync(DateTime od, DateTime doDatuma, CancellationToken cancellationToken)
        {
            var stavke = await context.StavkeFakture
                .Include(s => s.Faktura).ThenInclude(f => f.Kupac).ThenInclude(k => k.Opstina).ThenInclude(o => o.Drzava)
                .Include(s => s.Faktura).ThenInclude(f => f.Valuta)
                .Include(s => s.Faktura).ThenInclude(f => f.NacinPlacanja)
                .Include(s => s.Faktura).ThenInclude(f => f.VrstaDokumenta)
                .Include(s => s.Faktura).ThenInclude(f => f.Magacin)
                .Include(s => s.Artikal).ThenInclude(a => a.JedinicaMere)
                .Include(s => s.PoreskaStopa)
                .Where(s => s.Faktura.Datum >= od && s.Faktura.Datum <= doDatuma)
                .ToListAsync(cancellationToken);

            var rezultat = stavke.Select(s => new IzvestajStavkaDto(
                s.Faktura.BrojFakture,
                s.Faktura.Datum,
                s.Faktura.Kupac.Naziv,
                s.Faktura.Kupac.Opstina.Naziv,
                s.Faktura.Kupac.Opstina.Drzava.Naziv,
                s.Faktura.Valuta.Oznaka,
                s.Faktura.NacinPlacanja.Naziv,
                s.Faktura.VrstaDokumenta.Naziv,
                s.Faktura.Magacin.Naziv,
                s.Artikal.Naziv,
                s.Artikal.JedinicaMere.Oznaka,
                s.Kolicina,
                s.CenaPoJedinici,
                s.PoreskaStopa.Procenat)).ToList();

            return rezultat;
        }
    }
}
