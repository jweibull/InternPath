using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InternPath.Infrastructure.Persistence;

public sealed class InternPathDbContextFactory : IDesignTimeDbContextFactory<InternPathDbContext>
{
    public InternPathDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<InternPathDbContext>()
            .UseSqlite("Data Source=internpath.db")
            .Options;

        return new InternPathDbContext(options);
    }
}
