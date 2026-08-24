using InternPath.Domain.Entities;

namespace InternPath.Application.Contracts;

public sealed record DocumentResponse(
    Guid Id,
    Guid ProjectId,
    string Filename,
    DocumentStatus Status,
    DateTimeOffset CreatedAt);
