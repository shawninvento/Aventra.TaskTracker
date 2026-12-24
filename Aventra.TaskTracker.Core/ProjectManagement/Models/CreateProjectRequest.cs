using System.ComponentModel.DataAnnotations;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public class CreateProjectRequest
    {
        [Required(ErrorMessage = ProjectValidationCodes.TitleRequired)]
        [MaxLength(256, ErrorMessage = ProjectValidationCodes.TitleTooLong)]
        public string Title { get; init; }

        public string Description { get; init; }
    }
}
