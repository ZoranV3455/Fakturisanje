using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Microsoft.EntityFrameworkCore;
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

    }
}
