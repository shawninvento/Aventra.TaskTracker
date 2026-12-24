using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public enum UpdateProjectStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        ProjectNotFound = 100
    }

    public class UpdateProjectResponse : ManagerResponse<UpdateProjectStatus>
    {
        public override bool IsSuccessful => Status == UpdateProjectStatus.Success;
    }
}
