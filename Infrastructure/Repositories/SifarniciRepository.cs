using Application.Dtos;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class SifarniciRepository: ISifarniciRepository
    {
        private readonly FakturisanjeContext context;

        public SifarniciRepository(FakturisanjeContext context) {
            this.context = context;
        }

        public async Task<List<SifarnikDto>> GetValuteAsync(CancellationToken cancellationToken)
        {
            return await context.Valute
                .AsNoTracking()
                .Select(v => new SifarnikDto(v.Id, v.Oznaka, v.Naziv))
                .ToListAsync(cancellationToken);
        }
    }
}
