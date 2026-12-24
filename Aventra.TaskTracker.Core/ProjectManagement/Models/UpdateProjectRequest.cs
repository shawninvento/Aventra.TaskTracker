using System.ComponentModel.DataAnnotations;
using Aventra.TaskTracker.Data;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public class UpdateProjectRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ProjectValidationCodes.ProjectIdInvalid)]
        public int ProjectId { get; init; }

        [Required(ErrorMessage = ProjectValidationCodes.TitleRequired)]
        [MaxLength(256, ErrorMessage = ProjectValidationCodes.TitleTooLong)]
        public string Title { get; init; }

        public string Description { get; init; }

        [Required(ErrorMessage = ProjectValidationCodes.StatusRequired)]
        [EnumDataType(typeof(ProjectStatus), ErrorMessage = ProjectValidationCodes.StatusInvalid)]
        public ProjectStatus? Status { get; init; }
    }
}
