using InternPath.Application.Abstractions;
using InternPath.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InternPath.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IDocumentService, DocumentService>();
        return services;
    }
}
