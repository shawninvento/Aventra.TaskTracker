using System.ComponentModel.DataAnnotations;
using Aventra.TaskTracker.Core.ProjectManagement.Models;
using Aventra.TaskTracker.Data;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public class GetProjectTasksRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ProjectValidationCodes.ProjectIdInvalid)]
        public int? ProjectId { get; init; }

        [MaxLength(256, ErrorMessage = ProjectTaskValidationCodes.TitleTooLong)]
        public string Title { get; init; }

        [EnumDataType(typeof(ProjectTaskStatus), ErrorMessage = ProjectTaskValidationCodes.StatusInvalid)]
        public ProjectTaskStatus? Status { get; init; }
    }
}
