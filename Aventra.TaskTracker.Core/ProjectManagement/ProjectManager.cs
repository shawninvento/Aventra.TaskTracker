using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.Extensions;
using Aventra.TaskTracker.Core.Models;
using Aventra.TaskTracker.Core.ProjectManagement.Models;
using Aventra.TaskTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace Aventra.TaskTracker.Core.ProjectManagement
{
    public class ProjectManager : IProjectManager
    {
        private static readonly Expression<Func<Project, ProjectDto>> ProjectProjection = x => new ProjectDto
        {
            ProjectId = x.ProjectId,
            Title = x.Title,
            Description = x.Description,
            CreatedDate = x.CreatedDate,
            Status = (int)x.Status
        };
        private readonly TaskTrackerDb _db;

        public ProjectManager(TaskTrackerDb db)
        {
            _db = db;
        }

        public async Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new CreateProjectResponse
                {
                    Status = CreateProjectStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            Project project = new()
            {
                Title = request.Title,
                Description = request.Description,
                CreatedDate = DateTime.UtcNow,
                Status = ProjectStatus.New
            };

            try
            {
                _db.Projects.Add(project);
                await _db.SaveChangesAsync(cancellationToken);

                return new CreateProjectResponse
                {
                    Status = CreateProjectStatus.Success,
                    Data = project.ProjectId
                };
            }
            catch (Exception ex)
            {
                _db.Entry(project).State = EntityState.Detached;
                if (ex is OperationCanceledException)
                {
                    throw;
                }

                return new CreateProjectResponse
                {
                    Status = CreateProjectStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<UpdateProjectResponse> UpdateProjectAsync(UpdateProjectRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new UpdateProjectResponse
                {
                    Status = UpdateProjectStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            Project project = null;
            try
            {
                project = await _db.Projects.FindAsync(new object[] { request.ProjectId }, cancellationToken);
                if (project == null || project.Status == ProjectStatus.Deleted)
                {
                    return new UpdateProjectResponse { Status = UpdateProjectStatus.ProjectNotFound };
                }

                project.Title = request.Title;
                project.Description = request.Description;
                project.Status = request.Status.Value;

                await _db.SaveChangesAsync(cancellationToken);

                return new UpdateProjectResponse { Status = UpdateProjectStatus.Success };
            }
            catch (Exception ex)
            {
                if (project != null)
                {
                    _db.Entry(project).State = EntityState.Detached;
                }

                if (ex is OperationCanceledException)
                {
                    throw;
                }

                return new UpdateProjectResponse
                {
                    Status = UpdateProjectStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<DeleteProjectResponse> DeleteProjectAsync(DeleteProjectRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new DeleteProjectResponse
                {
                    Status = DeleteProjectStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            Project project = null;
            try
            {
                project = await _db.Projects.FindAsync(new object[] { request.ProjectId }, cancellationToken);
                if (project == null)
                {
                    return new DeleteProjectResponse { Status = DeleteProjectStatus.ProjectNotFound };
                }

                if (project.Status == ProjectStatus.Deleted)
                {
                    return new DeleteProjectResponse { Status = DeleteProjectStatus.AlreadyDeleted };
                }

                project.Status = ProjectStatus.Deleted;
                await _db.SaveChangesAsync(cancellationToken);

                return new DeleteProjectResponse { Status = DeleteProjectStatus.Success };
            }
            catch (Exception ex)
            {
                if (project != null)
                {
                    _db.Entry(project).State = EntityState.Detached;
                }

                if (ex is OperationCanceledException)
                {
                    throw;
                }

                return new DeleteProjectResponse
                {
                    Status = DeleteProjectStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<GetProjectResponse> GetProjectAsync(GetProjectRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new GetProjectResponse
                {
                    Status = GetProjectStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            try
            {
                ProjectDto project = await _db.Projects
                    .Where(x => x.ProjectId == request.ProjectId && x.Status != ProjectStatus.Deleted)
                    .Select(ProjectProjection)
                    .SingleOrDefaultAsync(cancellationToken);

                if (project == null)
                {
                    return new GetProjectResponse { Status = GetProjectStatus.ProjectNotFound };
                }

                return new GetProjectResponse
                {
                    Status = GetProjectStatus.Success,
                    Data = project
                };
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new GetProjectResponse
                {
                    Status = GetProjectStatus.Failed,
                    Exception = ex
                };
            }
        }

        public async Task<GetProjectsResponse> GetProjectsAsync(GetProjectsRequest request, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!request.TryValidate(out IReadOnlyList<ValidationError> errors))
            {
                return new GetProjectsResponse
                {
                    Status = GetProjectsStatus.ValidationFailed,
                    ValidationErrors = errors
                };
            }

            try
            {
                IQueryable<Project> query = request.Status.HasValue
                    ? _db.Projects.Where(x => x.Status == request.Status.Value)
                    : _db.Projects.Where(x => x.Status != ProjectStatus.Deleted);

                if (!string.IsNullOrWhiteSpace(request.Title))
                {
                    string title = request.Title.Trim();
                    query = query.Where(x => x.Title.Contains(title));
                }

                List<ProjectDto> projects = await query
                    .OrderBy(x => x.ProjectId)
                    .Select(ProjectProjection)
                    .ToListAsync(cancellationToken);

                return new GetProjectsResponse
                {
                    Status = GetProjectsStatus.Success,
                    Data = projects
                };
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                return new GetProjectsResponse
                {
                    Status = GetProjectsStatus.Failed,
                    Exception = ex
                };
            }
        }
    }
}
