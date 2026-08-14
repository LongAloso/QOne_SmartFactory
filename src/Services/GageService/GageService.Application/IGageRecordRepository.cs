using GageService.Domain;

namespace GageService.Application;

public interface IGageRecordRepository
{
    Task<IReadOnlyList<GageRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(GageRecord entity, CancellationToken cancellationToken = default);
}