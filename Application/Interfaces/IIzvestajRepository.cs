using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;

namespace Application.Interfaces
{
    public interface IIzvestajRepository
    {
        Task<List<IzvestajStavkaDto>> GetIzvestajAsync(DateTime od, DateTime doDatuma, CancellationToken cancellationToken );
    }
}
