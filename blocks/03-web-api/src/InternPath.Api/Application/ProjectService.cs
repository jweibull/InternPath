using InternPath.Api.Abstractions;
using InternPath.Api.Domain;
using InternPath.Api.Exceptions;
using InternPath.Api.Options;
using Microsoft.Extensions.Options;

namespace InternPath.Api.Application;

public sealed class ProjectService(
    IProjectRepository projects,
    IDocumentRepository documents,
    IOptions<CatalogOptions> catalogOptions,
    ILogger<ProjectService> logger) : IProjectService
{
    public async Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default)
    {
        var items = await projects.ListAsync(cancellationToken);
        return [.. items.Take(catalogOptions.Value.MaxPageSize)];
    }

    public async Task<Project> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await projects.GetByIdAsync(id, cancellationToken)
        ?? throw new ProjectNotFoundException(id);

    public async Task<Project> AddAsync(string name, string? description, CancellationToken cancellationToken = default)
    {
        var trimmed = RequireName(name);
        if (await projects.GetByNameAsync(trimmed, cancellationToken) is not null)
        {
            throw new DuplicateProjectNameException(trimmed);
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = trimmed,
            Description = description,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await projects.AddAsync(project, cancellationToken);
        logger.LogInformation("Created project {ProjectId} named {ProjectName}", project.Id, project.Name);
        return project;
    }

    public async Task<Project> UpdateAsync(
        Guid id,
        string name,
        string? description,
        CancellationToken cancellationToken = default)
    {
        var existing = await projects.GetByIdAsync(id, cancellationToken)
            ?? throw new ProjectNotFoundException(id);

        var trimmed = RequireName(name);
        var conflict = await projects.GetByNameAsync(trimmed, cancellationToken);
        if (conflict is not null && conflict.Id != id)
        {
            throw new DuplicateProjectNameException(trimmed);
        }

        var updated = existing with { Name = trimmed, Description = description };
        await projects.UpdateAsync(updated, cancellationToken);
        logger.LogInformation("Updated project {ProjectId}", id);
        return updated;
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(id, cancellationToken)
            ?? throw new ProjectNotFoundException(id);

        if (await documents.AnyForProjectAsync(id, cancellationToken))
        {
            throw new ProjectHasDocumentsException(id);
        }

        await projects.RemoveAsync(project, cancellationToken);
        logger.LogInformation("Removed project {ProjectId}", id);
    }

    private static string RequireName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name is required.", nameof(name));
        }

        return name.Trim();
    }
}
