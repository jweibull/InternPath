using InternPath.Application.Abstractions;
using InternPath.Application.Contracts;
using InternPath.Application.Mapping;
using InternPath.Application.Options;
using InternPath.Domain.Abstractions;
using InternPath.Domain.Entities;
using InternPath.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace InternPath.Application.Services;

public sealed class DocumentService(
    IProjectRepository projects,
    IDocumentRepository documents,
    IOptions<CatalogOptions> catalogOptions,
    ILogger<DocumentService> logger) : IDocumentService
{
    public async Task<IReadOnlyList<DocumentResponse>> ListAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);
        var items = await documents.ListByProjectAsync(projectId, cancellationToken);
        return [.. items.Select(document => document.ToResponse())];
    }

    public async Task<DocumentResponse> AddAsync(
        Guid projectId,
        CreateDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (string.IsNullOrWhiteSpace(request.Filename))
        {
            throw new ArgumentException("Filename is required.", nameof(request));
        }

        var document = new Document
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Filename = request.Filename.Trim(),
            Status = catalogOptions.Value.DefaultDocumentStatus,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await documents.AddAsync(document, cancellationToken);
        logger.LogInformation(
            "Created document {DocumentId} for project {ProjectId}",
            document.Id,
            projectId);
        return document.ToResponse();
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
