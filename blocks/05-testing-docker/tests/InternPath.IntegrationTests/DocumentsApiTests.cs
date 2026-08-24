using System.Net;
using System.Net.Http.Json;

namespace InternPath.IntegrationTests;

public sealed class DocumentsApiTests : IClassFixture<InternPathApiFactory>
{
    private readonly HttpClient _client;

    public DocumentsApiTests(InternPathApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_document_returns_201_for_existing_project()
    {
        var projectId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var response = await _client.PostAsJsonAsync(
            $"/projects/{projectId}/documents",
            new { filename = "specs.pdf" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<DocumentDto>();
        Assert.Equal("specs.pdf", body?.Filename);
        Assert.Equal(projectId, body?.ProjectId);
    }

    [Fact]
    public async Task Post_document_returns_404_when_project_is_missing()
    {
        var response = await _client.PostAsJsonAsync(
            $"/projects/{Guid.NewGuid()}/documents",
            new { filename = "specs.pdf" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_document_returns_400_when_filename_is_empty()
    {
        var projectId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var response = await _client.PostAsJsonAsync(
            $"/projects/{projectId}/documents",
            new { filename = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_project_returns_409_when_documents_exist()
    {
        var projectId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var response = await _client.DeleteAsync($"/projects/{projectId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private sealed record DocumentDto(Guid Id, Guid ProjectId, string Filename);
}
