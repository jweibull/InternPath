using InternPath.Domain.Abstractions;
using InternPath.Domain.Entities;
using InternPath.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InternPath.Infrastructure.Persistence.Repositories;

public sealed class ProjectRepository(InternPathDbContext db) : IProjectRepository
{
    public async Task<IReadOnlyList<Project>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.Projects
            .AsNoTracking()
            .OrderBy(project => project.Name)
            .ToListAsync(cancellationToken);

    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Projects.FirstOrDefaultAsync(project => project.Id == id, cancellationToken);

    public Task<Project?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(
                project => project.Name.ToLower() == name.ToLower(),
                cancellationToken);

    public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        db.Projects.Add(project);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Project project, CancellationToken cancellationToken = default)
    {
        db.Projects.Update(project);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Project project, CancellationToken cancellationToken = default)
    {
        db.Projects.Remove(project);
        await db.SaveChangesAsync(cancellationToken);
    }
}
