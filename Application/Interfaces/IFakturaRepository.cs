using System;
using System.Collections.Generic;
using System.Text;
using Domain;

namespace Application.Interfaces
{
    public interface IFakturaRepository
    {
        void Add(Faktura faktura);
        Task<bool> KupacPostojiAsync(int kupacId, CancellationToken cancellationToken);
        Task<bool> ArtikliPostojeAsync(List<int> artikalIds, CancellationToken cancellationToken);
    }
}
