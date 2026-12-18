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
        public UnitOfWork(FakturisanjeContext context)
        {
            this.context = context;
            Fakture = Fakture;
            Sifarnici = Sifarnici;
            Izvestaji = Izvestaji;

        }
        public async Task SaveAsync(CancellationToken cancellationToken)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
