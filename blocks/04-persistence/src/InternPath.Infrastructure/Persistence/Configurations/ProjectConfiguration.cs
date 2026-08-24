using InternPath.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InternPath.Infrastructure.Persistence.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        builder.HasKey(project => project.Id);
        builder.Property(project => project.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(project => project.Name).IsUnique();
        builder.Property(project => project.Description).HasMaxLength(2000);
        builder.Property(project => project.CreatedAt).IsRequired();

        builder.HasMany(project => project.Documents)
            .WithOne(document => document.Project)
            .HasForeignKey(document => document.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
