using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;

namespace Infrastructure
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly FakturisanjeContext context;
        public UnitOfWork(FakturisanjeContext context)
        {
            this.context = context;

        }
        public async Task SaveAsync(CancellationToken cancellationToken)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
