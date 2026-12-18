using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;

namespace Infrastructure
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly FakturisanjeContext context;
        public IFakturaRepository Fakture { get; }
        public ISifarniciRepository Sifarnici { get; }
        public IIzvestajRepository Izvestaji { get; }
        public UnitOfWork(FakturisanjeContext context, IFakturaRepository fakture, ISifarniciRepository sifarnici, IIzvestajRepository izvestaji)
        {
            this.context = context;
            Fakture = fakture;
            Sifarnici = sifarnici;
            Izvestaji = izvestaji;
        }
        public async Task SaveAsync(CancellationToken cancellationToken)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
