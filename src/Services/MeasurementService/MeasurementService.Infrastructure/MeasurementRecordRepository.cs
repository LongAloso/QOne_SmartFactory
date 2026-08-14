using MeasurementService.Application;
using MeasurementService.Domain;
using Microsoft.EntityFrameworkCore;

namespace MeasurementService.Infrastructure;

internal sealed class MeasurementRecordRepository(MeasurementServiceDbContext dbContext) : IMeasurementRecordRepository
{
    public async Task<IReadOnlyList<MeasurementRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(MeasurementRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}