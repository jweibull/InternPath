using InternPath.Abstractions;
using InternPath.Domain;
using InternPath.Exceptions;

namespace InternPath.Application;

public sealed class ProjectService(
    IProjectRepository projects,
    IDocumentRepository documents) : IProjectService
{
    public Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default) =>
        projects.ListAsync(cancellationToken);

    public async Task<Project> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await projects.GetByIdAsync(id, cancellationToken)
        ?? throw new ProjectNotFoundException(id);

    public async Task<Project> AddAsync(string name, string? description, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name is required.", nameof(name));
        }

        var trimmed = name.Trim();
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
        return project;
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
    }
}
