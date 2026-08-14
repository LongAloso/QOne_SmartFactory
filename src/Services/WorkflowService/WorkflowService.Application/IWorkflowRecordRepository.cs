using WorkflowService.Domain;

namespace WorkflowService.Application;

public interface IWorkflowRecordRepository
{
    Task<IReadOnlyList<WorkflowRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(WorkflowRecord entity, CancellationToken cancellationToken = default);
}