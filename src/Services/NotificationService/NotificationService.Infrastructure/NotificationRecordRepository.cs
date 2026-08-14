using NotificationService.Application;
using NotificationService.Domain;
using Microsoft.EntityFrameworkCore;

namespace NotificationService.Infrastructure;

internal sealed class NotificationRecordRepository(NotificationServiceDbContext dbContext) : INotificationRecordRepository
{
    public async Task<IReadOnlyList<NotificationRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(NotificationRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}