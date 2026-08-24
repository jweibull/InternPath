using InternPath.Application;
using InternPath.Application.Options;
using InternPath.Api.Middleware;
using InternPath.Domain.Entities;
using InternPath.Infrastructure;
using InternPath.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InternPath.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen();
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ApiExceptionHandler>();

        builder.Services.AddOptions<CatalogOptions>()
            .Bind(builder.Configuration.GetSection(CatalogOptions.SectionName))
            .Validate(options => options.MaxPageSize is > 0 and <= 200, "Catalog:MaxPageSize must be between 1 and 200.")
            .ValidateOnStart();

        var connectionString = builder.Configuration.GetConnectionString("InternPath")
            ?? throw new InvalidOperationException("Connection string 'InternPath' is missing.");
        var provider = builder.Configuration["Database:Provider"] ?? "Sqlite";

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(connectionString, provider);

        var app = builder.Build();

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<InternPathDbContext>();
            if (string.Equals(provider, "PostgreSQL", StringComparison.OrdinalIgnoreCase))
            {
                await db.Database.EnsureCreatedAsync();
            }
            else
            {
                await db.Database.MigrateAsync();
            }

            await SeedAsync(db);
        }

        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.MapControllers();
        await app.RunAsync();
    }

    public static async Task SeedAsync(InternPathDbContext db)
    {
        if (await db.Projects.AnyAsync())
        {
            return;
        }

        var lineA = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var lineB = Guid.Parse("22222222-2222-2222-2222-222222222222");

        db.Projects.AddRange(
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
            });

        db.Documents.AddRange(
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
            });

        await db.SaveChangesAsync();
    }
}
