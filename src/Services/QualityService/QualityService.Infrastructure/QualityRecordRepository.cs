using QualityService.Application;
using QualityService.Domain;
using Microsoft.EntityFrameworkCore;

namespace QualityService.Infrastructure;

internal sealed class QualityRecordRepository(QualityServiceDbContext dbContext) : IQualityRecordRepository
{
    public async Task<IReadOnlyList<QualityRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(QualityRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}