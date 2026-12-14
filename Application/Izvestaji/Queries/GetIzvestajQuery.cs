using Application.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Izvestaji.Queries
{
    public record GetIzvestajQuery(DateTime Od, DateTime Do) : IRequest<List<IzvestajStavkaDto>>;

    public class GetIzvestajHandler : IRequestHandler<GetIzvestajQuery, List<IzvestajStavkaDto>>
    {
        private readonly IIzvestajRepository repository;

        public GetIzvestajHandler(IIzvestajRepository repository)
        {
            this.repository = repository;
        }

        public async Task<List<IzvestajStavkaDto>> Handle(GetIzvestajQuery request, CancellationToken cancellationToken)
        {
            var rezultat = await repository.GetIzvestajAsync(request.Od, request.Do, cancellationToken);
            return rezultat;
        }
    }
}