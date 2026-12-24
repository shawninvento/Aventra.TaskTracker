using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public enum UpdateProjectTaskStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        ProjectTaskNotFound = 100
    }

    public class UpdateProjectTaskResponse : ManagerResponse<UpdateProjectTaskStatus>
    {
        public override bool IsSuccessful => Status == UpdateProjectTaskStatus.Success;
    }
}
