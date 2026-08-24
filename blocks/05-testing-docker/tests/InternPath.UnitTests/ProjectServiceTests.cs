using InternPath.Application.Contracts;
using InternPath.Application.Options;
using InternPath.Application.Services;
using InternPath.Domain.Abstractions;
using InternPath.Domain.Entities;
using InternPath.Domain.Exceptions;
using InternPath.UnitTests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace InternPath.UnitTests;

public sealed class ProjectServiceTests
{
    [Fact]
    public async Task AddAsync_rejects_duplicate_names()
    {
        var projects = new InMemoryProjectRepository();
        var documents = new InMemoryDocumentRepository();
        var sut = CreateSut(projects, documents);

        await sut.AddAsync(new CreateProjectRequest { Name = "Line A" });

        await Assert.ThrowsAsync<DuplicateProjectNameException>(
            () => sut.AddAsync(new CreateProjectRequest { Name = "line a" }));
    }

    [Fact]
    public async Task RemoveAsync_rejects_project_that_still_has_documents()
    {
        var projects = new InMemoryProjectRepository();
        var documents = new InMemoryDocumentRepository();
        var sut = CreateSut(projects, documents);

        var project = await sut.AddAsync(new CreateProjectRequest { Name = "Plant" });
        var documentService = new DocumentService(
            projects,
            documents,
            Options.Create(new CatalogOptions()),
            NullLogger<DocumentService>.Instance);
        await documentService.AddAsync(project.Id, new CreateDocumentRequest { Filename = "a.pdf" });

        await Assert.ThrowsAsync<ProjectHasDocumentsException>(() => sut.RemoveAsync(project.Id));
    }

    [Fact]
    public async Task RemoveAsync_does_not_call_repository_when_documents_exist()
    {
        var projectId = Guid.NewGuid();
        var project = new Project
        {
            Id = projectId,
            Name = "Plant",
            CreatedAt = DateTimeOffset.UtcNow
        };

        var projects = new Mock<IProjectRepository>();
        projects.Setup(repository => repository.GetByIdAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var documents = new Mock<IDocumentRepository>();
        documents.Setup(repository => repository.AnyForProjectAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var sut = CreateSut(projects.Object, documents.Object);

        await Assert.ThrowsAsync<ProjectHasDocumentsException>(() => sut.RemoveAsync(projectId));

        projects.Verify(
            repository => repository.RemoveAsync(
                It.IsAny<Project>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private static ProjectService CreateSut(
        IProjectRepository projects,
        IDocumentRepository documents) =>
        new(
            projects,
            documents,
            Options.Create(new CatalogOptions { MaxPageSize = 50 }),
            NullLogger<ProjectService>.Instance);
}
