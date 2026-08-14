using AnalyticsService.Domain;

namespace AnalyticsService.Application;

public sealed class AnalyticsRecordService(IAnalyticsRecordRepository repository)
{
    public Task<IReadOnlyList<AnalyticsRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<AnalyticsRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new AnalyticsRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}