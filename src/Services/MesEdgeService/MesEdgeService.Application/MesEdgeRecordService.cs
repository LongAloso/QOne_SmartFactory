using MesEdgeService.Domain;

namespace MesEdgeService.Application;

public sealed class MesEdgeRecordService(IMesEdgeRecordRepository repository)
{
    public Task<IReadOnlyList<MesEdgeRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<MesEdgeRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new MesEdgeRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}