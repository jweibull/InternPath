using InternPath.Api.Abstractions;
using InternPath.Api.Domain;

namespace InternPath.Api.Infrastructure;

public sealed class InMemoryDocumentRepository(InMemoryStore store) : IDocumentRepository
{
    public Task<IReadOnlyList<Document>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Document> result =
        [
            .. store.Documents
                .Where(document => document.ProjectId == projectId)
                .OrderBy(document => document.Filename)
        ];
        return Task.FromResult(result);
    }

    public Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(store.Documents.SingleOrDefault(document => document.Id == id));
    }

    public Task<bool> AnyForProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(store.Documents.Any(document => document.ProjectId == projectId));
    }

    public Task AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        store.Documents.Add(document);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Document document, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        store.Documents.Remove(document);
        return Task.CompletedTask;
    }
}
