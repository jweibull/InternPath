using InternPath.Abstractions;
using InternPath.Application;
using InternPath.Exceptions;
using InternPath.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace InternPath;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.AddSingleton<InMemoryStore>();
        builder.Services.AddScoped<IProjectRepository, InMemoryProjectRepository>();
        builder.Services.AddScoped<IDocumentRepository, InMemoryDocumentRepository>();
        builder.Services.AddScoped<IProjectService, ProjectService>();
        builder.Services.AddScoped<IDocumentService, DocumentService>();

        using var host = builder.Build();
        using var scope = host.Services.CreateScope();

        var projects = scope.ServiceProvider.GetRequiredService<IProjectService>();
        var documents = scope.ServiceProvider.GetRequiredService<IDocumentService>();
        var cancellationToken = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;

        try
        {
            return args switch
            {
                ["list-projects"] => await ListProjectsAsync(projects, cancellationToken),
                ["get-project", var id] => await GetProjectAsync(projects, id, cancellationToken),
                ["add-project", var name] => await AddProjectAsync(projects, name, null, cancellationToken),
                ["add-project", var name, var description] => await AddProjectAsync(projects, name, description, cancellationToken),
                ["remove-project", var id] => await RemoveProjectAsync(projects, id, cancellationToken),
                ["list-documents", var projectId] => await ListDocumentsAsync(documents, projectId, cancellationToken),
                ["add-document", var projectId, var filename] => await AddDocumentAsync(documents, projectId, filename, cancellationToken),
                _ => PrintHelp()
            };
        }
        catch (Exception exception) when (exception is ProjectNotFoundException
                                              or DuplicateProjectNameException
                                              or ProjectHasDocumentsException
                                              or ArgumentException
                                              or FormatException)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static async Task<int> ListProjectsAsync(IProjectService projects, CancellationToken cancellationToken)
    {
        foreach (var project in await projects.ListAsync(cancellationToken))
        {
            Console.WriteLine($"{project.Id}  {project.Name}  {project.Description}");
        }

        return 0;
    }

    private static async Task<int> GetProjectAsync(IProjectService projects, string id, CancellationToken cancellationToken)
    {
        var project = await projects.GetAsync(Guid.Parse(id), cancellationToken);
        Console.WriteLine($"{project.Id}  {project.Name}  {project.Description}  {project.CreatedAt:u}");
        return 0;
    }

    private static async Task<int> AddProjectAsync(
        IProjectService projects,
        string name,
        string? description,
        CancellationToken cancellationToken)
    {
        var project = await projects.AddAsync(name, description, cancellationToken);
        Console.WriteLine($"Created {project.Id}");
        return 0;
    }

    private static async Task<int> RemoveProjectAsync(IProjectService projects, string id, CancellationToken cancellationToken)
    {
        await projects.RemoveAsync(Guid.Parse(id), cancellationToken);
        Console.WriteLine("Removed.");
        return 0;
    }

    private static async Task<int> ListDocumentsAsync(
        IDocumentService documents,
        string projectId,
        CancellationToken cancellationToken)
    {
        foreach (var document in await documents.ListAsync(Guid.Parse(projectId), cancellationToken))
        {
            Console.WriteLine($"{document.Id}  {document.Filename}  {document.Status}");
        }

        return 0;
    }

    private static async Task<int> AddDocumentAsync(
        IDocumentService documents,
        string projectId,
        string filename,
        CancellationToken cancellationToken)
    {
        var document = await documents.AddAsync(Guid.Parse(projectId), filename, cancellationToken);
        Console.WriteLine($"Created {document.Id}");
        return 0;
    }

    private static int PrintHelp()
    {
        Console.WriteLine("""
            InternPath catalog (DI + in-memory)

            Commands:
              list-projects
              get-project <id>
              add-project <name> [description]
              remove-project <id>
              list-documents <projectId>
              add-document <projectId> <filename>
            """);
        return 0;
    }
}
