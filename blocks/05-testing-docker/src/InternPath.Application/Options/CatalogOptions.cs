using InternPath.Domain.Entities;

namespace InternPath.Application.Options;

public sealed class CatalogOptions
{
    public const string SectionName = "Catalog";

    public DocumentStatus DefaultDocumentStatus { get; set; } = DocumentStatus.Draft;

    public int MaxPageSize { get; set; } = 50;
}
