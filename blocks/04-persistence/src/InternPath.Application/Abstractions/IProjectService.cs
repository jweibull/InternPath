using InternPath.Application.Contracts;

namespace InternPath.Application.Abstractions;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<ProjectResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProjectResponse> AddAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);
    Task<ProjectResponse> UpdateAsync(Guid id, UpdateProjectRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
