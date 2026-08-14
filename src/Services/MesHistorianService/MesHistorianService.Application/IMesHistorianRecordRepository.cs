using MesHistorianService.Domain;

namespace MesHistorianService.Application;

public interface IMesHistorianRecordRepository
{
    Task<IReadOnlyList<MesHistorianRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(MesHistorianRecord entity, CancellationToken cancellationToken = default);
}