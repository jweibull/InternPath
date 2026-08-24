using InternPath.Api.Abstractions;
using InternPath.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace InternPath.Api.Controllers;

[ApiController]
[Route("projects/{projectId:guid}/documents")]
public sealed class ProjectDocumentsController(IDocumentService documents) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DocumentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<DocumentResponse>>> List(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var items = await documents.ListAsync(projectId, cancellationToken);
        return Ok(items.Select(document => document.ToResponse()).ToList());
    }

    [HttpPost]
    [ProducesResponseType(typeof(DocumentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentResponse>> Create(
        Guid projectId,
        [FromBody] CreateDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var document = await documents.AddAsync(projectId, request.Filename, cancellationToken);
        return Created($"/documents/{document.Id}", document.ToResponse());
    }
}
