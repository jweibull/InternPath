using InternPath.Abstractions;
using InternPath.Domain;
using InternPath.Exceptions;

namespace InternPath.Application;

public sealed class DocumentService(
    IProjectRepository projects,
    IDocumentRepository documents) : IDocumentService
{
    public async Task<IReadOnlyList<Document>> ListAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);
        return await documents.ListByProjectAsync(projectId, cancellationToken);
    }

    public async Task<Document> AddAsync(Guid projectId, string filename, CancellationToken cancellationToken = default)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (string.IsNullOrWhiteSpace(filename))
        {
            throw new ArgumentException("Filename is required.", nameof(filename));
        }

        var document = new Document
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Filename = filename.Trim(),
            Status = DocumentStatus.Draft,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await documents.AddAsync(document, cancellationToken);
        return document;
    }

    private async Task EnsureProjectExistsAsync(Guid projectId, CancellationToken cancellationToken)
    {
        if (await projects.GetByIdAsync(projectId, cancellationToken) is null)
        {
            throw new ProjectNotFoundException(projectId);
        }
    }
}
