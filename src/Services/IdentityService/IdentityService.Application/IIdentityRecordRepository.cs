using IdentityService.Domain;

namespace IdentityService.Application;

public interface IIdentityRecordRepository
{
    Task<IReadOnlyList<IdentityRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(IdentityRecord entity, CancellationToken cancellationToken = default);
}