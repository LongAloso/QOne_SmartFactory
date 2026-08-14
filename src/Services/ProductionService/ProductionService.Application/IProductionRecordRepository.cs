using ProductionService.Domain;

namespace ProductionService.Application;

public interface IProductionRecordRepository
{
    Task<IReadOnlyList<ProductionRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ProductionRecord entity, CancellationToken cancellationToken = default);
}