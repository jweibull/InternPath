using InternPath.Domain;

namespace InternPath.Abstractions;

public interface IDocumentService
{
    Task<IReadOnlyList<Document>> ListAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<Document> AddAsync(Guid projectId, string filename, CancellationToken cancellationToken = default);
}
