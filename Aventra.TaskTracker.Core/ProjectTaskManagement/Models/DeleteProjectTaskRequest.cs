using System.ComponentModel.DataAnnotations;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public class DeleteProjectTaskRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ProjectTaskValidationCodes.ProjectTaskIdInvalid)]
        public int ProjectTaskId { get; init; }
    }
}
