namespace InternPath.Domain.Exceptions;

public sealed class ProjectHasDocumentsException(Guid projectId)
    : Exception($"Project '{projectId}' still has documents and cannot be removed.")
{
    public Guid ProjectId { get; } = projectId;
}
