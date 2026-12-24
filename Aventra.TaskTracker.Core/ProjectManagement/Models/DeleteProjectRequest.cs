using System.ComponentModel.DataAnnotations;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public class DeleteProjectRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ProjectValidationCodes.ProjectIdInvalid)]
        public int ProjectId { get; init; }
    }
}
