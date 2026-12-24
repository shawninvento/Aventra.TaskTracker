using System.ComponentModel.DataAnnotations;
using Aventra.TaskTracker.Data;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public class GetProjectsRequest
    {
        [MaxLength(256, ErrorMessage = ProjectValidationCodes.TitleTooLong)]
        public string Title { get; init; }

        [EnumDataType(typeof(ProjectStatus), ErrorMessage = ProjectValidationCodes.StatusInvalid)]
        public ProjectStatus? Status { get; init; }
    }
}
