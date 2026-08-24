using InternPath.Abstractions;
using InternPath.Domain;

namespace InternPath.Infrastructure;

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
}
