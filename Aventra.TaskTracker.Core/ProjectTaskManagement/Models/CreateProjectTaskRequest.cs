using System.ComponentModel.DataAnnotations;
using Aventra.TaskTracker.Core.ProjectManagement.Models;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public class CreateProjectTaskRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ProjectValidationCodes.ProjectIdInvalid)]
        public int ProjectId { get; init; }

        [Required(ErrorMessage = ProjectTaskValidationCodes.TitleRequired)]
        [MaxLength(256, ErrorMessage = ProjectTaskValidationCodes.TitleTooLong)]
        public string Title { get; init; }

        public string Description { get; init; }
    }
}
