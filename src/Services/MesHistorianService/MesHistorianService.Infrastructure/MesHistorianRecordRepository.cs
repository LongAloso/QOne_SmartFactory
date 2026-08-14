using MesHistorianService.Application;
using MesHistorianService.Domain;
using Microsoft.EntityFrameworkCore;

namespace MesHistorianService.Infrastructure;

internal sealed class MesHistorianRecordRepository(MesHistorianServiceDbContext dbContext) : IMesHistorianRecordRepository
{
    public async Task<IReadOnlyList<MesHistorianRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(MesHistorianRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}