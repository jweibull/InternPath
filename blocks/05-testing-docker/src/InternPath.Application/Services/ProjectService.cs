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

public sealed class ProjectService(
    IProjectRepository projects,
    IDocumentRepository documents,
    IOptions<CatalogOptions> catalogOptions,
    ILogger<ProjectService> logger) : IProjectService
{
    public async Task<IReadOnlyList<ProjectResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var items = await projects.ListAsync(cancellationToken);
        return [.. items.Take(catalogOptions.Value.MaxPageSize).Select(project => project.ToResponse())];
    }

    public async Task<ProjectResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(id, cancellationToken)
            ?? throw new ProjectNotFoundException(id);
        return project.ToResponse();
    }

    public async Task<ProjectResponse> AddAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var name = RequireName(request.Name);
        if (await projects.GetByNameAsync(name, cancellationToken) is not null)
        {
            throw new DuplicateProjectNameException(name);
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = request.Description,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await projects.AddAsync(project, cancellationToken);
        logger.LogInformation("Created project {ProjectId} named {ProjectName}", project.Id, project.Name);
        return project.ToResponse();
    }

    public async Task<ProjectResponse> UpdateAsync(
        Guid id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await projects.GetByIdAsync(id, cancellationToken)
            ?? throw new ProjectNotFoundException(id);

        var name = RequireName(request.Name);
        var conflict = await projects.GetByNameAsync(name, cancellationToken);
        if (conflict is not null && conflict.Id != id)
        {
            throw new DuplicateProjectNameException(name);
        }

        existing.Name = name;
        existing.Description = request.Description;
        await projects.UpdateAsync(existing, cancellationToken);
        logger.LogInformation("Updated project {ProjectId}", id);
        return existing.ToResponse();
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
