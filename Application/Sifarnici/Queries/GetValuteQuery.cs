using Application.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Sifarnici.Queries
{
    public record GetValuteQuery : IRequest<List<SifarnikDto>>;

    public class GetValuteHandler : IRequestHandler<GetValuteQuery, List<SifarnikDto>>
    {
        private readonly ISifarniciRepository repository;

        public GetValuteHandler(ISifarniciRepository repository)
        {
            this.repository = repository;

        }
        public async Task<List<SifarnikDto>> Handle(GetValuteQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetValuteAsync(cancellationToken);
        }
    }
}
