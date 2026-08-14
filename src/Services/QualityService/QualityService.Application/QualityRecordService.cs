using QualityService.Domain;

namespace QualityService.Application;

public sealed class QualityRecordService(IQualityRecordRepository repository)
{
    public Task<IReadOnlyList<QualityRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<QualityRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new QualityRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}