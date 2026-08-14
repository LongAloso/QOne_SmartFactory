using ConfigService.Application;
using ConfigService.Domain;
using Microsoft.EntityFrameworkCore;

namespace ConfigService.Infrastructure;

internal sealed class ConfigRecordRepository(ConfigServiceDbContext dbContext) : IConfigRecordRepository
{
    public async Task<IReadOnlyList<ConfigRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(ConfigRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}