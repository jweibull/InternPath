using InternPath.Api.Domain;

namespace InternPath.Api.Contracts;

public sealed record DocumentResponse(
    Guid Id,
    Guid ProjectId,
    string Filename,
    DocumentStatus Status,
    DateTimeOffset CreatedAt);
