using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public enum GetProjectStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        ProjectNotFound = 100
    }

    public class GetProjectResponse : ManagerResponse<GetProjectStatus, ProjectDto>
    {
        public override bool IsSuccessful => Status == GetProjectStatus.Success;
    }
}
