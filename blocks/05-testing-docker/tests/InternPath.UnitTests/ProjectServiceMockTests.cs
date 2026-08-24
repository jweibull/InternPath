using InternPath.Application.Options;
using InternPath.Application.Services;
using InternPath.Domain.Abstractions;
using InternPath.Domain.Entities;
using InternPath.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace InternPath.UnitTests;

public sealed class ProjectServiceMockTests
{
    [Fact]
    public async Task RemoveAsync_does_not_call_repository_when_documents_exist()
    {
        var projectId = Guid.NewGuid();
        var project = new Project { Id = projectId, Name = "Line A", CreatedAt = DateTimeOffset.UtcNow };

        var projects = new Mock<IProjectRepository>();
        projects.Setup(repository => repository.GetByIdAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var documents = new Mock<IDocumentRepository>();
        documents.Setup(repository => repository.AnyForProjectAsync(projectId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var sut = new ProjectService(
            projects.Object,
            documents.Object,
            Options.Create(new CatalogOptions()),
            NullLogger<ProjectService>.Instance);

        await Assert.ThrowsAsync<ProjectHasDocumentsException>(() => sut.RemoveAsync(projectId));

        projects.Verify(
            repository => repository.RemoveAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
