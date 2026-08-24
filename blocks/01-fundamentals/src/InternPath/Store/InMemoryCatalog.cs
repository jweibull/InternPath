using InternPath.Domain;
using InternPath.Exceptions;

namespace InternPath.Store;

public sealed class InMemoryCatalog
{
    private readonly List<Project> _projects;
    private readonly List<Document> _documents;

    public InMemoryCatalog()
    {
        var lineA = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var lineB = Guid.Parse("22222222-2222-2222-2222-222222222222");

        _projects =
        [
            new Project
            {
                Id = lineA,
                Name = "Line A",
                Description = "Assembly line A",
                CreatedAt = DateTimeOffset.Parse("2026-01-10T09:00:00Z")
            },
            new Project
            {
                Id = lineB,
                Name = "Line B",
                Description = "Assembly line B",
                CreatedAt = DateTimeOffset.Parse("2026-02-01T12:00:00Z")
            }
        ];

        _documents =
        [
            new Document
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                ProjectId = lineA,
                Filename = "manual.pdf",
                Status = DocumentStatus.Published,
                CreatedAt = DateTimeOffset.Parse("2026-01-11T10:00:00Z")
            },
            new Document
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                ProjectId = lineA,
                Filename = "draft.docx",
                Status = DocumentStatus.Draft,
                CreatedAt = DateTimeOffset.Parse("2026-01-12T11:00:00Z")
            }
        ];
    }

    public Task<IReadOnlyList<Project>> ListProjectsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Project> result = [.. _projects.OrderBy(project => project.Name)];
        return Task.FromResult(result);
    }

    public Task<Project> GetProjectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var project = _projects.SingleOrDefault(item => item.Id == id)
            ?? throw new ProjectNotFoundException(id);
        return Task.FromResult(project);
    }

    public Task<Project?> FindProjectByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        // Checkpoint: this comparison is case-sensitive. "line a" does not find "Line A".
        var project = _projects.SingleOrDefault(item => item.Name == name);
        return Task.FromResult(project);
    }

    public Task<Project> AddProjectAsync(string name, string? description, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name is required.", nameof(name));
        }

        if (_projects.Any(item => item.Name == name))
        {
            throw new DuplicateProjectNameException(name);
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _projects.Add(project);
        return Task.FromResult(project);
    }

    public Task RemoveProjectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var project = _projects.SingleOrDefault(item => item.Id == id)
            ?? throw new ProjectNotFoundException(id);

        if (_documents.Any(document => document.ProjectId == id))
        {
            throw new ProjectHasDocumentsException(id);
        }

        _projects.Remove(project);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Document>> ListDocumentsAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_projects.All(project => project.Id != projectId))
        {
            throw new ProjectNotFoundException(projectId);
        }

        IReadOnlyList<Document> result =
        [
            .. _documents
                .Where(document => document.ProjectId == projectId)
                .OrderBy(document => document.Filename)
        ];

        return Task.FromResult(result);
    }

    public Task<Document> AddDocumentAsync(
        Guid projectId,
        string filename,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_projects.All(project => project.Id != projectId))
        {
            throw new ProjectNotFoundException(projectId);
        }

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

        _documents.Add(document);
        return Task.FromResult(document);
    }
}
