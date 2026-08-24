namespace InternPath.Api.Domain;

public sealed record Document
{
    public required Guid Id { get; init; }
    public required Guid ProjectId { get; init; }
    public required string Filename { get; init; }
    public required DocumentStatus Status { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
