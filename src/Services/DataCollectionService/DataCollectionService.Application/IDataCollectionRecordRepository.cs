using DataCollectionService.Domain;

namespace DataCollectionService.Application;

public interface IDataCollectionRecordRepository
{
    Task<IReadOnlyList<DataCollectionRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(DataCollectionRecord entity, CancellationToken cancellationToken = default);
}