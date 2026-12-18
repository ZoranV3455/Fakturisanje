using Application.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Sifarnici.Queries
{
    public record GetValuteQuery : IRequest<List<SifarnikDto>>;

    public class GetValuteHandler : IRequestHandler<GetValuteQuery, List<SifarnikDto>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetValuteHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<List<SifarnikDto>> Handle(GetValuteQuery request, CancellationToken cancellationToken)
        {
            return await unitOfWork.Sifarnici.GetValuteAsync(cancellationToken);
        }
    }
}