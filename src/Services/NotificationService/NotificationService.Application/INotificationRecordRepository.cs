using NotificationService.Domain;

namespace NotificationService.Application;

public interface INotificationRecordRepository
{
    Task<IReadOnlyList<NotificationRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(NotificationRecord entity, CancellationToken cancellationToken = default);
}