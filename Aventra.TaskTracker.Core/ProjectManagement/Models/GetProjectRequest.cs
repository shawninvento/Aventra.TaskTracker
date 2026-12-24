using System.ComponentModel.DataAnnotations;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public class GetProjectRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ProjectValidationCodes.ProjectIdInvalid)]
        public int ProjectId { get; init; }
    }
}
