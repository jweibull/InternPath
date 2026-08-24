using InternPath.Api.Abstractions;
using InternPath.Api.Domain;
using InternPath.Api.Exceptions;
using InternPath.Api.Options;
using Microsoft.Extensions.Options;

namespace InternPath.Api.Application;

public sealed class DocumentService(
    IProjectRepository projects,
    IDocumentRepository documents,
    IOptions<CatalogOptions> catalogOptions,
    ILogger<DocumentService> logger) : IDocumentService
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
            Status = catalogOptions.Value.DefaultDocumentStatus,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await documents.AddAsync(document, cancellationToken);
        logger.LogInformation(
            "Created document {DocumentId} for project {ProjectId} with status {Status}",
            document.Id,
            projectId,
            document.Status);
        return document;
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await documents.GetByIdAsync(id, cancellationToken)
            ?? throw new DocumentNotFoundException(id);

        await documents.RemoveAsync(document, cancellationToken);
        logger.LogInformation("Removed document {DocumentId}", id);
    }

    private async Task EnsureProjectExistsAsync(Guid projectId, CancellationToken cancellationToken)
    {
        if (await projects.GetByIdAsync(projectId, cancellationToken) is null)
        {
            throw new ProjectNotFoundException(projectId);
        }
    }
}
