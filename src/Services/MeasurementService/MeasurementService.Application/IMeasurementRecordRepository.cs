using MeasurementService.Domain;

namespace MeasurementService.Application;

public interface IMeasurementRecordRepository
{
    Task<IReadOnlyList<MeasurementRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(MeasurementRecord entity, CancellationToken cancellationToken = default);
}