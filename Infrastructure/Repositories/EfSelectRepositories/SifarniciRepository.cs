using Application.Dtos;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class SifarniciRepository : ISifarniciRepository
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
        public async Task<SifarniciZaFakturuDto> GetSviSifarniciAsync(CancellationToken cancellationToken)
        {
            return new SifarniciZaFakturuDto(
                await context.Drzave.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken),
                await context.Opstine.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken),
                await context.Valute.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken),
                await context.NaciniPlacanja.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken),
                await context.VrsteDokumenta.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken),
                await context.Magacini.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken),
                await context.JediniceMere.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken),
                await context.PoreskeStope.AsNoTracking().Select(x => new SifarnikDto(x.Id, x.Oznaka, x.Naziv)).ToListAsync(cancellationToken));
        }
    }
}
