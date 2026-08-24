using InternPath.Domain.Abstractions;
using InternPath.Domain.Entities;

namespace InternPath.UnitTests.Fakes;

public sealed class InMemoryDocumentRepository : IDocumentRepository
{
    private readonly List<Document> _documents = [];

    public Task<IReadOnlyList<Document>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Document>>(
            [.. _documents.Where(document => document.ProjectId == projectId)]);

    public Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_documents.SingleOrDefault(document => document.Id == id));

    public Task<bool> AnyForProjectAsync(Guid projectId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_documents.Any(document => document.ProjectId == projectId));

    public Task AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        _documents.Add(document);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Document document, CancellationToken cancellationToken = default)
    {
        _documents.Remove(document);
        return Task.CompletedTask;
    }
}
