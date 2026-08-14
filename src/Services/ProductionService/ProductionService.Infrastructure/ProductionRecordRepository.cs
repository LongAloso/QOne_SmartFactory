using ProductionService.Application;
using ProductionService.Domain;
using Microsoft.EntityFrameworkCore;

namespace ProductionService.Infrastructure;

internal sealed class ProductionRecordRepository(ProductionServiceDbContext dbContext) : IProductionRecordRepository
{
    public async Task<IReadOnlyList<ProductionRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(ProductionRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}