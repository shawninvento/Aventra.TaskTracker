using System;
using System.Collections.Generic;

namespace Aventra.TaskTracker.Data
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public ProjectStatus Status { get; set; }
        public ICollection<ProjectTask> Tasks { get; } = new List<ProjectTask>();
    }
}
