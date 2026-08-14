using DataCollectionService.Application;
using DataCollectionService.Domain;
using Microsoft.EntityFrameworkCore;

namespace DataCollectionService.Infrastructure;

internal sealed class DataCollectionRecordRepository(DataCollectionServiceDbContext dbContext) : IDataCollectionRecordRepository
{
    public async Task<IReadOnlyList<DataCollectionRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(DataCollectionRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}