using GageService.Application;
using GageService.Domain;
using Microsoft.EntityFrameworkCore;

namespace GageService.Infrastructure;

internal sealed class GageRecordRepository(GageServiceDbContext dbContext) : IGageRecordRepository
{
    public async Task<IReadOnlyList<GageRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(GageRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}