using AuditLoggingService.Domain;

namespace AuditLoggingService.Application;

public sealed class AuditLoggingRecordService(IAuditLoggingRecordRepository repository)
{
    public Task<IReadOnlyList<AuditLoggingRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<AuditLoggingRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new AuditLoggingRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}