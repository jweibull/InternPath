using InternPath.Api.Domain;

namespace InternPath.Api.Abstractions;

public interface IProjectService
{
    Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default);
    Task<Project> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Project> AddAsync(string name, string? description, CancellationToken cancellationToken = default);
    Task<Project> UpdateAsync(Guid id, string name, string? description, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
