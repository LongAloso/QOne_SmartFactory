using MesEdgeService.Application;
using MesEdgeService.Domain;
using Microsoft.EntityFrameworkCore;

namespace MesEdgeService.Infrastructure;

internal sealed class MesEdgeRecordRepository(MesEdgeServiceDbContext dbContext) : IMesEdgeRecordRepository
{
    public async Task<IReadOnlyList<MesEdgeRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(MesEdgeRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}