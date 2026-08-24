using InternPath.Application.Contracts;
using InternPath.Domain.Entities;

namespace InternPath.Application.Mapping;

public static class EntityMapping
{
    public static ProjectResponse ToResponse(this Project project) =>
        new(project.Id, project.Name, project.Description, project.CreatedAt);

    public static DocumentResponse ToResponse(this Document document) =>
        new(document.Id, document.ProjectId, document.Filename, document.Status, document.CreatedAt);
}
