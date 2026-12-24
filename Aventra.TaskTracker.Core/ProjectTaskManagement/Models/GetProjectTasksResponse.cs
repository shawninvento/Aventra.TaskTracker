using System.Collections.Generic;
using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement.Models
{
    public enum GetProjectTasksStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3
    }

    public class GetProjectTasksResponse : ManagerResponse<GetProjectTasksStatus, IReadOnlyList<ProjectTaskDto>>
    {
        public override bool IsSuccessful => Status == GetProjectTasksStatus.Success;
    }
}
