namespace InternPath.Application.Contracts;

public sealed record ProjectResponse(Guid Id, string Name, string? Description, DateTimeOffset CreatedAt);
