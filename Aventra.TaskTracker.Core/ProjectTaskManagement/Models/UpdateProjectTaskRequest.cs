using System.ComponentModel.DataAnnotations;
using Aventra.TaskTracker.Data;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public class UpdateProjectTaskRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ProjectTaskValidationCodes.ProjectTaskIdInvalid)]
        public int ProjectTaskId { get; init; }

        [Required(ErrorMessage = ProjectTaskValidationCodes.TitleRequired)]
        [MaxLength(256, ErrorMessage = ProjectTaskValidationCodes.TitleTooLong)]
        public string Title { get; init; }

        public string Description { get; init; }

        [Required(ErrorMessage = ProjectTaskValidationCodes.StatusRequired)]
        [EnumDataType(typeof(ProjectTaskStatus), ErrorMessage = ProjectTaskValidationCodes.StatusInvalid)]
        public ProjectTaskStatus? Status { get; init; }
    }
}
