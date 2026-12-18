using Application.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Izvestaji.Queries
{
    public record GetIzvestajQuery(DateTime Od, DateTime Do) : IRequest<List<IzvestajStavkaDto>>;

    public class GetIzvestajHandler : IRequestHandler<GetIzvestajQuery, List<IzvestajStavkaDto>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetIzvestajHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<IzvestajStavkaDto>> Handle(GetIzvestajQuery request, CancellationToken cancellationToken)
        {
            return await unitOfWork.Izvestaji.GetIzvestajAsync(request.Od, request.Do, cancellationToken);
        }
    }
}