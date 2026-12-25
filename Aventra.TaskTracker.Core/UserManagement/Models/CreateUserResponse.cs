using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.UserManagement.Models
{
    public enum CreateUserStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3,
        DuplicateUserName = 100
    }

    public class CreateUserResponse : ManagerResponse<CreateUserStatus, int?>
    {
        public override bool IsSuccessful => Status == CreateUserStatus.Success;
    }
}
