using AuditLoggingService.Application;
using AuditLoggingService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AuditLoggingService.Infrastructure;

internal sealed class AuditLoggingRecordRepository(AuditLoggingServiceDbContext dbContext) : IAuditLoggingRecordRepository
{
    public async Task<IReadOnlyList<AuditLoggingRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(AuditLoggingRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}