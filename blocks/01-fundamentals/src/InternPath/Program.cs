using InternPath.Domain;
using InternPath.Exceptions;
using InternPath.Store;

namespace InternPath;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cts.Cancel();
        };

        var catalog = new InMemoryCatalog();

        try
        {
            return args switch
            {
                ["list-projects"] => await ListProjectsAsync(catalog, cts.Token),
                ["get-project", var id] => await GetProjectAsync(catalog, id, cts.Token),
                ["find-project", var name] => await FindProjectAsync(catalog, name, cts.Token),
                ["add-project", var name] => await AddProjectAsync(catalog, name, description: null, cts.Token),
                ["add-project", var name, var description] => await AddProjectAsync(catalog, name, description, cts.Token),
                ["remove-project", var id] => await RemoveProjectAsync(catalog, id, cts.Token),
                ["list-documents", var projectId] => await ListDocumentsAsync(catalog, projectId, cts.Token),
                ["add-document", var projectId, var filename] => await AddDocumentAsync(catalog, projectId, filename, cts.Token),
                _ => PrintHelp()
            };
        }
        catch (OperationCanceledException)
        {
            Console.Error.WriteLine("Cancelled.");
            return 130;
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

    private static async Task<int> ListProjectsAsync(InMemoryCatalog catalog, CancellationToken cancellationToken)
    {
        var projects = await catalog.ListProjectsAsync(cancellationToken);
        foreach (var project in projects)
        {
            Console.WriteLine($"{project.Id}  {project.Name}  {project.Description}");
        }

        return 0;
    }

    private static async Task<int> GetProjectAsync(InMemoryCatalog catalog, string id, CancellationToken cancellationToken)
    {
        var project = await catalog.GetProjectAsync(Guid.Parse(id), cancellationToken);
        PrintProject(project);
        return 0;
    }

    private static async Task<int> FindProjectAsync(InMemoryCatalog catalog, string name, CancellationToken cancellationToken)
    {
        var project = await catalog.FindProjectByNameAsync(name, cancellationToken);
        if (project is null)
        {
            Console.Error.WriteLine($"No project named '{name}' was found.");
            return 1;
        }

        PrintProject(project);
        return 0;
    }

    private static async Task<int> AddProjectAsync(
        InMemoryCatalog catalog,
        string name,
        string? description,
        CancellationToken cancellationToken)
    {
        var project = await catalog.AddProjectAsync(name, description, cancellationToken);
        Console.WriteLine($"Created {project.Id}");
        return 0;
    }

    private static async Task<int> RemoveProjectAsync(InMemoryCatalog catalog, string id, CancellationToken cancellationToken)
    {
        await catalog.RemoveProjectAsync(Guid.Parse(id), cancellationToken);
        Console.WriteLine("Removed.");
        return 0;
    }

    private static async Task<int> ListDocumentsAsync(
        InMemoryCatalog catalog,
        string projectId,
        CancellationToken cancellationToken)
    {
        var documents = await catalog.ListDocumentsAsync(Guid.Parse(projectId), cancellationToken);
        foreach (var document in documents)
        {
            Console.WriteLine($"{document.Id}  {document.Filename}  {document.Status}");
        }

        return 0;
    }

    private static async Task<int> AddDocumentAsync(
        InMemoryCatalog catalog,
        string projectId,
        string filename,
        CancellationToken cancellationToken)
    {
        var document = await catalog.AddDocumentAsync(Guid.Parse(projectId), filename, cancellationToken);
        Console.WriteLine($"Created {document.Id}");
        return 0;
    }

    private static void PrintProject(Project project) =>
        Console.WriteLine($"{project.Id}  {project.Name}  {project.Description}  {project.CreatedAt:u}");

    private static int PrintHelp()
    {
        Console.WriteLine("""
            InternPath catalog (in-memory)

            Commands:
              list-projects
              get-project <id>
              find-project <name>
              add-project <name> [description]
              remove-project <id>
              list-documents <projectId>
              add-document <projectId> <filename>
            """);
        return 0;
    }
}
