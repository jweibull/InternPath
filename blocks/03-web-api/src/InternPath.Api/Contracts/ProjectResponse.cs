namespace InternPath.Api.Contracts;

public sealed record ProjectResponse(Guid Id, string Name, string? Description, DateTimeOffset CreatedAt);
