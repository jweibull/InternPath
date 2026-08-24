using InternPath.Application.Contracts;

namespace InternPath.Application.Abstractions;

public interface IDocumentService
{
    Task<IReadOnlyList<DocumentResponse>> ListAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<DocumentResponse> AddAsync(Guid projectId, CreateDocumentRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
