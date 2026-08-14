using DocumentService.Domain;

namespace DocumentService.Application;

public sealed class DocumentRecordService(IDocumentRecordRepository repository)
{
    public Task<IReadOnlyList<DocumentRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<DocumentRecord> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new DocumentRecord { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}