using MesEdgeService.Domain;

namespace MesEdgeService.Application;

public interface IMesEdgeRecordRepository
{
    Task<IReadOnlyList<MesEdgeRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(MesEdgeRecord entity, CancellationToken cancellationToken = default);
}