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
        private readonly IUnitOfWork unitOfWork;

        public GetFakturaByIdHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<FakturaDto?> Handle(GetFakturaByIdQuery request, CancellationToken cancellationToken)
        {
            return await unitOfWork.Fakture.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}
