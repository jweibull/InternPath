using InternPath.Api.Contracts;
using InternPath.Api.Domain;

namespace InternPath.Api.Contracts;

public static class ContractMapping
{
    public static ProjectResponse ToResponse(this Project project) =>
        new(project.Id, project.Name, project.Description, project.CreatedAt);

    public static DocumentResponse ToResponse(this Document document) =>
        new(document.Id, document.ProjectId, document.Filename, document.Status, document.CreatedAt);
}
