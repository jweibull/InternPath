namespace InternPath.Api.Exceptions;

public sealed class ProjectNotFoundException(Guid projectId)
    : Exception($"Project '{projectId}' was not found.")
{
    public Guid ProjectId { get; } = projectId;
}
