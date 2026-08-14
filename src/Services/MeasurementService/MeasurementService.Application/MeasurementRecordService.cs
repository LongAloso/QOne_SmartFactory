using MeasurementService.Domain;

namespace MeasurementService.Application;

public sealed class MeasurementRecordService(IMeasurementRecordRepository repository)
{
    public Task<IReadOnlyList<MeasurementRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<MeasurementRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new MeasurementRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}