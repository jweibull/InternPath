using InternPath.Api.Domain;

namespace InternPath.Api.Options;

public sealed class CatalogOptions
{
    public const string SectionName = "Catalog";

    public DocumentStatus DefaultDocumentStatus { get; set; } = DocumentStatus.Draft;

    public int MaxPageSize { get; set; } = 50;

    /// <summary>
    /// Dummy secret for the configuration checkpoint. Override with Catalog__DemoSecret.
    /// Never log the value.
    /// </summary>
    public string DemoSecret { get; set; } = string.Empty;
}
