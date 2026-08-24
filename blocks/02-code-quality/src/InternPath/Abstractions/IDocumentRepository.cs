using InternPath.Domain;

namespace InternPath.Abstractions;

public interface IDocumentRepository
{
    Task<IReadOnlyList<Document>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<bool> AnyForProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task AddAsync(Document document, CancellationToken cancellationToken = default);
}
