using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.ProjectTaskManagement.Models;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement
{
    public interface IProjectTaskManager
    {
        Task<CreateProjectTaskResponse> CreateProjectTaskAsync(CreateProjectTaskRequest request, CancellationToken cancellationToken = default);

        Task<UpdateProjectTaskResponse> UpdateProjectTaskAsync(UpdateProjectTaskRequest request, CancellationToken cancellationToken = default);

        Task<DeleteProjectTaskResponse> DeleteProjectTaskAsync(DeleteProjectTaskRequest request, CancellationToken cancellationToken = default);

        Task<GetProjectTaskResponse> GetProjectTaskAsync(GetProjectTaskRequest request, CancellationToken cancellationToken = default);

        Task<GetProjectTasksResponse> GetProjectTasksAsync(GetProjectTasksRequest request, CancellationToken cancellationToken = default);
    }
}
