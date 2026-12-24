using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public enum CreateProjectStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        DuplicateProject = 100
    }

    public class CreateProjectResponse : ManagerResponse<CreateProjectStatus, int?>
    {
        public override bool IsSuccessful => Status == CreateProjectStatus.Success;
    }
}
