using System;

namespace Aventra.TaskTracker.Data
{
    public class ProjectTask
    {
        public int ProjectTaskId { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public ProjectTaskStatus Status { get; set; }
        public Project Project { get; set; }
    }
}
