namespace InternPath.Domain.Entities;

public sealed class Document
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Filename { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Project? Project { get; set; }
}
