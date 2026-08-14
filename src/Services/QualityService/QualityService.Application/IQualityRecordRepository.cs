using QualityService.Domain;

namespace QualityService.Application;

public interface IQualityRecordRepository
{
    Task<IReadOnlyList<QualityRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(QualityRecord entity, CancellationToken cancellationToken = default);
}