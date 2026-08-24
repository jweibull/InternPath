using InternPath.Api.Domain;

namespace InternPath.Api.Infrastructure;

public sealed class InMemoryStore
{
    public List<Project> Projects { get; } =
    [
        new()
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Line A",
            Description = "Assembly line A",
            CreatedAt = DateTimeOffset.Parse("2026-01-10T09:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Line B",
            Description = "Assembly line B",
            CreatedAt = DateTimeOffset.Parse("2026-02-01T12:00:00Z")
        }
    ];

    public List<Document> Documents { get; } =
    [
        new()
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            ProjectId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Filename = "manual.pdf",
            Status = DocumentStatus.Published,
            CreatedAt = DateTimeOffset.Parse("2026-01-11T10:00:00Z")
        },
        new()
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            ProjectId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Filename = "draft.docx",
            Status = DocumentStatus.Draft,
            CreatedAt = DateTimeOffset.Parse("2026-01-12T11:00:00Z")
        }
    ];
}
