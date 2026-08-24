using InternPath.Api.Abstractions;
using InternPath.Api.Application;
using InternPath.Api.Infrastructure;
using InternPath.Api.Middleware;
using InternPath.Api.Options;

namespace InternPath.Api;

public class Program
{
    public static void Main(string[] args)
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

        builder.Services.AddSingleton<InMemoryStore>();
        builder.Services.AddScoped<IProjectRepository, InMemoryProjectRepository>();
        builder.Services.AddScoped<IDocumentRepository, InMemoryDocumentRepository>();
        builder.Services.AddScoped<IProjectService, ProjectService>();
        builder.Services.AddScoped<IDocumentService, DocumentService>();

        var app = builder.Build();

        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        var catalog = app.Configuration.GetSection(CatalogOptions.SectionName).Get<CatalogOptions>();
        app.Logger.LogInformation(
            "Catalog options loaded. DefaultDocumentStatus={Status}, DemoSecretConfigured={SecretConfigured}",
            catalog?.DefaultDocumentStatus,
            !string.IsNullOrWhiteSpace(catalog?.DemoSecret));

        app.MapControllers();
        app.Run();
    }
}
