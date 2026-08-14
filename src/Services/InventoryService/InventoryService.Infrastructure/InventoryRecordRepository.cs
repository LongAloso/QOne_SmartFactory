using InventoryService.Application;
using InventoryService.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure;

internal sealed class InventoryRecordRepository(InventoryServiceDbContext dbContext) : IInventoryRecordRepository
{
    public async Task<IReadOnlyList<InventoryRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(InventoryRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}