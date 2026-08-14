using DataCollectionService.Domain;

namespace DataCollectionService.Application;

public sealed class DataCollectionRecordService(IDataCollectionRecordRepository repository)
{
    public Task<IReadOnlyList<DataCollectionRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<DataCollectionRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new DataCollectionRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}