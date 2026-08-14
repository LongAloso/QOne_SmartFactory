using NotificationService.Domain;

namespace NotificationService.Application;

public sealed class NotificationRecordService(INotificationRecordRepository repository)
{
    public Task<IReadOnlyList<NotificationRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<NotificationRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new NotificationRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}