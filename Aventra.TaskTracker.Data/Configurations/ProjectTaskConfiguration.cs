using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aventra.TaskTracker.Data.Configurations
{
    public class ProjectTaskConfiguration : IEntityTypeConfiguration<ProjectTask>
    {
        public void Configure(EntityTypeBuilder<ProjectTask> builder)
        {
            builder.ToTable("t_project_task");

            builder.HasKey(x => x.ProjectTaskId);

            builder.Property(x => x.ProjectTaskId)
                .HasColumnName("project_task_id")
                .UseIdentityColumn();

            builder.Property(x => x.ProjectId)
                .HasColumnName("project_id")
                .IsRequired();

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

            builder.HasOne(x => x.Project)
                .WithMany(x => x.Tasks)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            DateTime createdDate = new(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc);
            int taskId = 1;
            for (int projectId = 1; projectId <= 5; projectId++)
            {
                for (int taskNumber = 1; taskNumber <= 5; taskNumber++)
                {
                    builder.HasData(new ProjectTask
                    {
                        ProjectTaskId = taskId++,
                        ProjectId = projectId,
                        Title = $"Example project {projectId} - Task {taskNumber}",
                        CreatedDate = createdDate,
                        Status = ProjectTaskStatus.New
                    });
                }
            }
        }
    }
}
