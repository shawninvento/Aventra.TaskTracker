using System;

namespace Aventra.TaskTracker.Core.ProjectManagement
{
    public class ProjectDto
    {
        public int ProjectId { get; init; }
        public string Title { get; init; }
        public string Description { get; init; }
        public DateTime CreatedDate { get; init; }
        public int Status { get; init; }
    }
}
