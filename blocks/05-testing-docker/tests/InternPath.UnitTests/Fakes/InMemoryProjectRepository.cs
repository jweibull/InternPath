using InternPath.Domain.Abstractions;
using InternPath.Domain.Entities;

namespace InternPath.UnitTests.Fakes;

public sealed class InMemoryProjectRepository : IProjectRepository
{
    private readonly List<Project> _projects = [];

    public Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Project>>([.. _projects.OrderBy(project => project.Name)]);

    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_projects.SingleOrDefault(project => project.Id == id));

    public Task<Project?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        Task.FromResult(
            _projects.SingleOrDefault(project =>
                string.Equals(project.Name, name, StringComparison.OrdinalIgnoreCase)));

    public Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        _projects.Add(project);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Project project, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task RemoveAsync(Project project, CancellationToken cancellationToken = default)
    {
        _projects.Remove(project);
        return Task.CompletedTask;
    }
}
