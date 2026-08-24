using System.ComponentModel.DataAnnotations;

namespace InternPath.Application.Contracts;

public sealed class CreateProjectRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public required string Name { get; init; }

    [StringLength(2000)]
    public string? Description { get; init; }
}
