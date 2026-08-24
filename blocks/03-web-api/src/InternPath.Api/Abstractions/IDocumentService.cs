using InternPath.Api.Domain;

namespace InternPath.Api.Abstractions;

public interface IDocumentService
{
    Task<IReadOnlyList<Document>> ListAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<Document> AddAsync(Guid projectId, string filename, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
