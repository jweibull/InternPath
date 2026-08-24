using InternPath.Api.Abstractions;
using InternPath.Api.Domain;

namespace InternPath.Api.Infrastructure;

public sealed class InMemoryProjectRepository(InMemoryStore store) : IProjectRepository
{
    public Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Project> result = [.. store.Projects.OrderBy(project => project.Name)];
        return Task.FromResult(result);
    }

    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(store.Projects.SingleOrDefault(project => project.Id == id));
    }

    public Task<Project?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(
            store.Projects.SingleOrDefault(project =>
                string.Equals(project.Name, name, StringComparison.OrdinalIgnoreCase)));
    }

    public Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        store.Projects.Add(project);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Project project, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var index = store.Projects.FindIndex(item => item.Id == project.Id);
        if (index >= 0)
        {
            store.Projects[index] = project;
        }

        return Task.CompletedTask;
    }

    public Task RemoveAsync(Project project, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        store.Projects.Remove(project);
        return Task.CompletedTask;
    }
}
