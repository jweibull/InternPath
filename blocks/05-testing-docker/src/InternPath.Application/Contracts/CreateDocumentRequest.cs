using System.ComponentModel.DataAnnotations;

namespace InternPath.Application.Contracts;

public sealed class CreateDocumentRequest
{
    [Required]
    [StringLength(260, MinimumLength = 1)]
    public required string Filename { get; init; }
}
