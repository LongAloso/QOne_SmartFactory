using DocumentService.Application;
using DocumentService.Domain;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure;

internal sealed class DocumentRecordRepository(DocumentServiceDbContext dbContext) : IDocumentRecordRepository
{
    public async Task<IReadOnlyList<DocumentRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync(DocumentRecord entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}