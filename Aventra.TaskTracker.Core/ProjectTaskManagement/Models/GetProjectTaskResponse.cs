using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public enum GetProjectTaskStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        ProjectTaskNotFound = 100
    }

    public class GetProjectTaskResponse : ManagerResponse<GetProjectTaskStatus, ProjectTaskDto>
    {
        public override bool IsSuccessful => Status == GetProjectTaskStatus.Success;
    }
}
