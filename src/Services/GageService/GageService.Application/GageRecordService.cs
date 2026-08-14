using GageService.Domain;

namespace GageService.Application;

public sealed class GageRecordService(IGageRecordRepository repository)
{
    public Task<IReadOnlyList<GageRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<GageRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new GageRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}