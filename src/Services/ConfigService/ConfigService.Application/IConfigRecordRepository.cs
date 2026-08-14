using ConfigService.Domain;

namespace ConfigService.Application;

public interface IConfigRecordRepository
{
    Task<IReadOnlyList<ConfigRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ConfigRecord entity, CancellationToken cancellationToken = default);
}