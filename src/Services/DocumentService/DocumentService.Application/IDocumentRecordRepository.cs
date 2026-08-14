using DocumentService.Domain;

namespace DocumentService.Application;

public interface IDocumentRecordRepository
{
    Task<IReadOnlyList<DocumentRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(DocumentRecord entity, CancellationToken cancellationToken = default);
}