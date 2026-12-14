using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Fakture.Queries
{
    public record GetFakturaByIdQuery(int Id) : IRequest<FakturaDto?>;
    public class GetFakturaByIdHandler : IRequestHandler<GetFakturaByIdQuery, FakturaDto?>
    {
        private readonly IFakturaRepository repository;

        public GetFakturaByIdHandler(IFakturaRepository repository)
        {
            this.repository = repository;
        }

        public async Task<FakturaDto?> Handle(GetFakturaByIdQuery request, CancellationToken cancellationToken)
        {
            var faktura = await repository.GetByIdAsync(request.Id, cancellationToken);
            return faktura;
        }
    }
}
