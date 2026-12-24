using System;
using Aventra.TaskTracker.Data;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement
{
    public class ProjectTaskDto
    {
        public int ProjectTaskId { get; init; }
        public int ProjectId { get; init; }
        public string Title { get; init; }
        public string Description { get; init; }
        public DateTime CreatedDate { get; init; }
        public ProjectTaskStatus Status { get; init; }
    }
}
