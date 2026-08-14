using IdentityService.Domain;

namespace IdentityService.Application;

public sealed class IdentityRecordService(IIdentityRecordRepository repository)
{
    public Task<IReadOnlyList<IdentityRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<IdentityRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new IdentityRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}