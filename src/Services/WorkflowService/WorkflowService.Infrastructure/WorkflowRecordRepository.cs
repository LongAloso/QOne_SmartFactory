using WorkflowService.Application;
using WorkflowService.Domain;
using Microsoft.EntityFrameworkCore;

namespace WorkflowService.Infrastructure;

internal sealed class WorkflowRecordRepository(WorkflowServiceDbContext dbContext) : IWorkflowRecordRepository
{
    public async Task<IReadOnlyList<WorkflowRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(WorkflowRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}