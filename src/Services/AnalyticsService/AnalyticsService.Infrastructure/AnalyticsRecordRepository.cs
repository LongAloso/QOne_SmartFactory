using AnalyticsService.Application;
using AnalyticsService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AnalyticsService.Infrastructure;

internal sealed class AnalyticsRecordRepository(AnalyticsServiceDbContext dbContext) : IAnalyticsRecordRepository
{
    public async Task<IReadOnlyList<AnalyticsRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(AnalyticsRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}