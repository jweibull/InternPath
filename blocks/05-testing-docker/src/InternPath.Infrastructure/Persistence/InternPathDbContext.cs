using InternPath.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InternPath.Infrastructure.Persistence;

public sealed class InternPathDbContext(DbContextOptions<InternPathDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InternPathDbContext).Assembly);
    }
}
