using InventoryService.Domain;

namespace InventoryService.Application;

public interface IInventoryRecordRepository
{
    Task<IReadOnlyList<InventoryRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(InventoryRecord entity, CancellationToken cancellationToken = default);
}