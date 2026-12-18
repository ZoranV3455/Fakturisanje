using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using MediatR;

namespace Application.Sifarnici.Queries
{
    public record GetSifarniciQuery : IRequest<SifarniciZaFakturuDto>;

    public class GetSifarniciHandler : IRequestHandler<GetSifarniciQuery, SifarniciZaFakturuDto>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetSifarniciHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<SifarniciZaFakturuDto> Handle(GetSifarniciQuery request, CancellationToken cancellationToken)
        {
            return await unitOfWork.Sifarnici.GetSviSifarniciAsync(cancellationToken);
        }
    }
}

