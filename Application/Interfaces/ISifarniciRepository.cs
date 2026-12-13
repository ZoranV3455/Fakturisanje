using Application.Dtos;

namespace Application.Interfaces
{
    public interface ISifarniciRepository
    {
        Task<List<SifarnikDto>> GetValuteAsync(CancellationToken cancellationToken);
        Task<SifarniciZaFakturuDto> GetSviSifarniciAsync(CancellationToken cancellationToken);

    }
}
