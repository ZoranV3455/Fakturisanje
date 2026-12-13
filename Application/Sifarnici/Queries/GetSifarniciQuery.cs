using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using MediatR;

namespace Application.Sifarnici.Queries
{
    public record GetSifarniciQuery : IRequest<SifarniciZaFakturuDto>;
    public class GetSifarniciHandler: IRequestHandler<GetSifarniciQuery, SifarniciZaFakturuDto>
    {
        private readonly ISifarniciRepository repository;

        public GetSifarniciHandler(ISifarniciRepository repository)
        {
            this.repository = repository;
        }
        public async Task<SifarniciZaFakturuDto> Handle(GetSifarniciQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetSviSifarniciAsync(cancellationToken);
        }
    }
    
 }

