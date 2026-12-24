using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public enum DeleteProjectTaskStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        ProjectTaskNotFound = 100,
        AlreadyDeleted = 101
    }

    public class DeleteProjectTaskResponse : ManagerResponse<DeleteProjectTaskStatus>
    {
        public override bool IsSuccessful => Status == DeleteProjectTaskStatus.Success;
    }
}
