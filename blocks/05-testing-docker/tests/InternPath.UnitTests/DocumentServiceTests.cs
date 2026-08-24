using InternPath.Application.Contracts;
using InternPath.Application.Options;
using InternPath.Application.Services;
using InternPath.Domain.Exceptions;
using InternPath.UnitTests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace InternPath.UnitTests;

public sealed class DocumentServiceTests
{
    [Fact]
    public async Task AddAsync_fails_when_project_does_not_exist()
    {
        var sut = new DocumentService(
            new InMemoryProjectRepository(),
            new InMemoryDocumentRepository(),
            Options.Create(new CatalogOptions()),
            NullLogger<DocumentService>.Instance);

        await Assert.ThrowsAsync<ProjectNotFoundException>(
            () => sut.AddAsync(Guid.NewGuid(), new CreateDocumentRequest { Filename = "a.pdf" }));
    }
}
