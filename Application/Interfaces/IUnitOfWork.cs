using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        IFakturaRepository Fakture { get; }
        ISifarniciRepository Sifarnici { get; }
        IIzvestajRepository Izvestaji { get; }
        Task SaveAsync(CancellationToken cancellationToken);
    }
}
