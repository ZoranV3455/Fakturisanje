using Application.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IFakturaRepository
    {
        void Add(Faktura faktura);
        Task<bool> KupacPostojiAsync(int kupacId, CancellationToken cancellationToken);
        Task<bool> ArtikliPostojeAsync(List<int> artikalIds, CancellationToken cancellationToken);
        Task<FakturaDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
