using AuditLoggingService.Domain;

namespace AuditLoggingService.Application;

public interface IAuditLoggingRecordRepository
{
    Task<IReadOnlyList<AuditLoggingRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(AuditLoggingRecord entity, CancellationToken cancellationToken = default);
}