using ProductionService.Domain;

namespace ProductionService.Application;

public sealed class ProductionRecordService(IProductionRecordRepository repository)
{
    public Task<IReadOnlyList<ProductionRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<ProductionRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new ProductionRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}