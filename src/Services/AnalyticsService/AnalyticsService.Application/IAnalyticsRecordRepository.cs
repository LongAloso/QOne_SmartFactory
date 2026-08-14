using AnalyticsService.Domain;

namespace AnalyticsService.Application;

public interface IAnalyticsRecordRepository
{
    Task<IReadOnlyList<AnalyticsRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(AnalyticsRecord entity, CancellationToken cancellationToken = default);
}