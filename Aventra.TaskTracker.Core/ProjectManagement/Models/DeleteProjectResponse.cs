using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public enum DeleteProjectStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        ProjectNotFound = 100,
        AlreadyDeleted = 101
    }

    public class DeleteProjectResponse : ManagerResponse<DeleteProjectStatus>
    {
        public override bool IsSuccessful => Status == DeleteProjectStatus.Success;
    }
}
