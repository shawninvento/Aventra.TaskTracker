using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.Extensions;
using Aventra.TaskTracker.Core.Models;
using Aventra.TaskTracker.Core.ProjectTaskManagement.Models;
using Aventra.TaskTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace Aventra.TaskTracker.Core.ProjectTaskManagement
{
    public class ProjectTaskManager : IProjectTaskManager
    {
        private static readonly Expression<Func<ProjectTask, ProjectTaskDto>> TaskProjection = x => new ProjectTaskDto
        {
            ProjectTaskId = x.ProjectTaskId,
            ProjectId = x.ProjectId,
            Title = x.Title,
            Description = x.Description,
            CreatedDate = x.CreatedDate,
            Status = x.Status
        };
        private readonly TaskTrackerDb _db;

        public ProjectTaskManager(TaskTrackerDb db)
        {
            _db = db;
        }

        public async Task<CreateProjectTaskResponse> CreateProjectTaskAsync(CreateProjectTaskRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new CreateProjectTaskResponse
                {
                    Status = CreateProjectTaskStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            ProjectTask task = null;
            try
            {
                bool projectExists = await _db.Projects.AnyAsync(
                    x => x.ProjectId == request.ProjectId && x.Status != ProjectStatus.Deleted,
                    cancellationToken);

                if (!projectExists)
                {
                    return new CreateProjectTaskResponse { Status = CreateProjectTaskStatus.ProjectNotFound };
                }

                task = new ProjectTask
                {
                    ProjectId = request.ProjectId,
                    Title = request.Title,
                    Description = request.Description,
                    CreatedDate = DateTime.UtcNow,
                    Status = ProjectTaskStatus.New
                };

                _db.ProjectTasks.Add(task);
                await _db.SaveChangesAsync(cancellationToken);

                return new CreateProjectTaskResponse
                {
                    Status = CreateProjectTaskStatus.Success,
                    Data = task.ProjectTaskId
                };
            }
            catch (Exception ex)
            {
                if (task != null)
                {
                    _db.Entry(task).State = EntityState.Detached;
                }

                if (ex is OperationCanceledException)
                {
                    throw;
                }

                return new CreateProjectTaskResponse
                {
                    Status = CreateProjectTaskStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<UpdateProjectTaskResponse> UpdateProjectTaskAsync(UpdateProjectTaskRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new UpdateProjectTaskResponse
                {
                    Status = UpdateProjectTaskStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            ProjectTask task = null;
            try
            {
                task = await _db.ProjectTasks.SingleOrDefaultAsync(
                    x => x.ProjectTaskId == request.ProjectTaskId &&
                         x.Status != ProjectTaskStatus.Deleted &&
                         x.Project.Status != ProjectStatus.Deleted,
                    cancellationToken);

                if (task == null)
                {
                    return new UpdateProjectTaskResponse { Status = UpdateProjectTaskStatus.ProjectTaskNotFound };
                }

                task.Title = request.Title;
                task.Description = request.Description;
                task.Status = request.Status.Value;

                await _db.SaveChangesAsync(cancellationToken);

                return new UpdateProjectTaskResponse { Status = UpdateProjectTaskStatus.Success };
            }
            catch (Exception ex)
            {
                if (task != null)
                {
                    _db.Entry(task).State = EntityState.Detached;
                }

                if (ex is OperationCanceledException)
                {
                    throw;
                }

                return new UpdateProjectTaskResponse
                {
                    Status = UpdateProjectTaskStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<DeleteProjectTaskResponse> DeleteProjectTaskAsync(DeleteProjectTaskRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new DeleteProjectTaskResponse
                {
                    Status = DeleteProjectTaskStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            ProjectTask task = null;
            try
            {
                task = await _db.ProjectTasks.SingleOrDefaultAsync(
                    x => x.ProjectTaskId == request.ProjectTaskId && x.Project.Status != ProjectStatus.Deleted,
                    cancellationToken);

                if (task == null)
                {
                    return new DeleteProjectTaskResponse { Status = DeleteProjectTaskStatus.ProjectTaskNotFound };
                }

                if (task.Status == ProjectTaskStatus.Deleted)
                {
                    return new DeleteProjectTaskResponse { Status = DeleteProjectTaskStatus.AlreadyDeleted };
                }

                task.Status = ProjectTaskStatus.Deleted;
                await _db.SaveChangesAsync(cancellationToken);

                return new DeleteProjectTaskResponse { Status = DeleteProjectTaskStatus.Success };
            }
            catch (Exception ex)
            {
                if (task != null)
                {
                    _db.Entry(task).State = EntityState.Detached;
                }

                if (ex is OperationCanceledException)
                {
                    throw;
                }

                return new DeleteProjectTaskResponse
                {
                    Status = DeleteProjectTaskStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<GetProjectTaskResponse> GetProjectTaskAsync(GetProjectTaskRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new GetProjectTaskResponse
                {
                    Status = GetProjectTaskStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            try
            {
                ProjectTaskDto task = await _db.ProjectTasks
                    .Where(x => x.ProjectTaskId == request.ProjectTaskId &&
                                x.Status != ProjectTaskStatus.Deleted &&
                                x.Project.Status != ProjectStatus.Deleted)
                    .Select(TaskProjection)
                    .SingleOrDefaultAsync(cancellationToken);

                if (task == null)
                {
                    return new GetProjectTaskResponse { Status = GetProjectTaskStatus.ProjectTaskNotFound };
                }

                return new GetProjectTaskResponse
                {
                    Status = GetProjectTaskStatus.Success,
                    Data = task
                };
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new GetProjectTaskResponse
                {
                    Status = GetProjectTaskStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<GetProjectTasksResponse> GetProjectTasksAsync(GetProjectTasksRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new GetProjectTasksResponse
                {
                    Status = GetProjectTasksStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            try
            {
                IQueryable<ProjectTask> query = _db.ProjectTasks.Where(x => x.Project.Status != ProjectStatus.Deleted);
                query = request.Status.HasValue
                    ? query.Where(x => x.Status == request.Status.Value)
                    : query.Where(x => x.Status != ProjectTaskStatus.Deleted);

                if (request.ProjectId.HasValue)
                {
                    query = query.Where(x => x.ProjectId == request.ProjectId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.Title))
                {
                    string title = request.Title.Trim();
                    query = query.Where(x => x.Title.Contains(title));
                }

                List<ProjectTaskDto> tasks = await query
                    .OrderBy(x => x.ProjectTaskId)
                    .Select(TaskProjection)
                    .ToListAsync(cancellationToken);

                return new GetProjectTasksResponse
                {
                    Status = GetProjectTasksStatus.Success,
                    Data = tasks
                };
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new GetProjectTasksResponse
                {
                    Status = GetProjectTasksStatus.Failed,
                    Exception = ex
                };
            }
        }
    }
}
