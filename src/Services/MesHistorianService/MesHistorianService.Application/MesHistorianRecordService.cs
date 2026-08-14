using MesHistorianService.Domain;

namespace MesHistorianService.Application;

public sealed class MesHistorianRecordService(IMesHistorianRecordRepository repository)
{
    public Task<IReadOnlyList<MesHistorianRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<MesHistorianRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new MesHistorianRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}