using InternPath.Domain.Abstractions;
using InternPath.Domain.Entities;
using InternPath.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InternPath.Infrastructure.Persistence.Repositories;

public sealed class DocumentRepository(InternPathDbContext db) : IDocumentRepository
{
    public async Task<IReadOnlyList<Document>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken = default) =>
        await db.Documents
            .AsNoTracking()
            .Where(document => document.ProjectId == projectId)
            .OrderBy(document => document.Filename)
            .ToListAsync(cancellationToken);

    public Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Documents.FirstOrDefaultAsync(document => document.Id == id, cancellationToken);

    public Task<bool> AnyForProjectAsync(Guid projectId, CancellationToken cancellationToken = default) =>
        db.Documents.AsNoTracking().AnyAsync(document => document.ProjectId == projectId, cancellationToken);

    public async Task AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        db.Documents.Add(document);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Document document, CancellationToken cancellationToken = default)
    {
        db.Documents.Remove(document);
        await db.SaveChangesAsync(cancellationToken);
    }
}
