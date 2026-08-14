using ConfigService.Domain;

namespace ConfigService.Application;

public sealed class ConfigRecordService(IConfigRecordRepository repository)
{
    public Task<IReadOnlyList<ConfigRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<ConfigRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new ConfigRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}