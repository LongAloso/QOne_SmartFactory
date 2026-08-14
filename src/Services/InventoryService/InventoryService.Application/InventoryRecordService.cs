using InventoryService.Domain;

namespace InventoryService.Application;

public sealed class InventoryRecordService(IInventoryRecordRepository repository)
{
    public Task<IReadOnlyList<InventoryRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<InventoryRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new InventoryRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}