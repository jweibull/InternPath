using InternPath.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace InternPath.Api.Controllers;

[ApiController]
[Route("documents")]
public sealed class DocumentsController(IDocumentService documents) : ControllerBase
{
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await documents.RemoveAsync(id, cancellationToken);
        return NoContent();
    }
}
