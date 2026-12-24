using System.Collections.Generic;
using Aventra.TaskTracker.Core.Models;

namespace Aventra.TaskTracker.Core.ProjectManagement.Models
{
    public enum GetProjectsStatus
    {
        Undefined = 0,
        Success = 1,
        ValidationFailed = 2,
        Failed = 3
    }

    public class GetProjectsResponse : ManagerResponse<GetProjectsStatus, IReadOnlyList<ProjectDto>>
    {
        public override bool IsSuccessful => Status == GetProjectsStatus.Success;
    }
}
