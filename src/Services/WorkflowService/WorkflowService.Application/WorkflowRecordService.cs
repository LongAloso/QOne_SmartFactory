using WorkflowService.Domain;

namespace WorkflowService.Application;

public sealed class WorkflowRecordService(IWorkflowRecordRepository repository)
{
    public Task<IReadOnlyList<WorkflowRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<WorkflowRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new WorkflowRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}