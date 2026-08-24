using InternPath.Domain.Entities;

namespace InternPath.Domain.Abstractions;

public interface IDocumentRepository
{
    Task<IReadOnlyList<Document>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AnyForProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task AddAsync(Document document, CancellationToken cancellationToken = default);
    Task RemoveAsync(Document document, CancellationToken cancellationToken = default);
}
