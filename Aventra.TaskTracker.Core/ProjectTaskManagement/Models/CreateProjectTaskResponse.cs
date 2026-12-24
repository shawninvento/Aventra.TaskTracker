using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public enum CreateProjectTaskStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        ProjectNotFound = 100
    }

    public class CreateProjectTaskResponse : ManagerResponse<CreateProjectTaskStatus, int?>
    {
        public override bool IsSuccessful => Status == CreateProjectTaskStatus.Success;
    }
}
