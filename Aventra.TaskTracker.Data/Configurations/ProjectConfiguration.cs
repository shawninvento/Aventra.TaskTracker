using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aventra.TaskTracker.Data.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("t_project");

            builder.HasKey(x => x.ProjectId);

            builder.Property(x => x.ProjectId)
                .HasColumnName("project_id")
                .UseIdentityColumn();

            builder.Property(x => x.Title)
                .HasColumnName("title")
                .HasMaxLength(256)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("description")
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(x => x.CreatedDate)
                .HasColumnName("created_date")
                .HasColumnType("datetime")
                .IsRequired();

            builder.Property(x => x.Status)
                .HasColumnName("status")
                .HasConversion<int>()
                .IsRequired();

            DateTime createdDate = new(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc);
            for (int id = 1; id <= 5; id++)
            {
                builder.HasData(new Project
                {
                    ProjectId = id,
                    Title = $"Example project {id}",
                    Description = $"Description of project {id}",
                    CreatedDate = createdDate,
                    Status = ProjectStatus.New
                });
            }
        }
    }
}
