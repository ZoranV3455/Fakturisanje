using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class IzvestajEfSelectRepository: IIzvestajRepository
    {
        private readonly FakturisanjeContext context;

        public IzvestajEfSelectRepository(FakturisanjeContext context)
        {
            this.context = context;
        }

        public async Task<List<IzvestajStavkaDto>> GetIzvestajAsync(DateTime od, DateTime doDatuma, CancellationToken cancellationToken)
        {
            var rezultat = await context.StavkeFakture
                .AsNoTracking()
                .Where(s => s.Faktura.Datum >= od && s.Faktura.Datum <= doDatuma)
                .Select(s => new IzvestajStavkaDto(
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
                    s.PoreskaStopa.Procenat))
                .ToListAsync(cancellationToken);

            return rezultat;
        }
    }
}
