using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.ProjectManagement;
using Aventra.TaskTracker.Core.ProjectManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Aventra.TaskTracker.Api.Controllers
{
    [ApiController]
    [ProducesResponseType(400)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    [Route("api/projects")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectManager _manager;
        private readonly ILogger<ProjectsController> _logger;

        public ProjectsController(IProjectManager manager, ILogger<ProjectsController> logger)
        {
            _manager = manager;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ProjectDto[]), 200)]
        public async Task<IActionResult> GetProjectsAsync([FromQuery] GetProjectsRequest request, CancellationToken cancellationToken)
        {
            GetProjectsResponse response = await _manager.GetProjectsAsync(request, cancellationToken);

            return response.Status switch
            {
                GetProjectsStatus.Success => Ok(response.Data),
                GetProjectsStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                _ => ServerError(response.Exception)
            };
        }

        [HttpGet("{id:int}", Name = "GetProject")]
        [ProducesResponseType(typeof(ProjectDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetProjectAsync(int id, CancellationToken cancellationToken)
        {
            GetProjectResponse response = await _manager.GetProjectAsync(new GetProjectRequest { ProjectId = id }, cancellationToken);

            return response.Status switch
            {
                GetProjectStatus.Success => Ok(response.Data),
                GetProjectStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                GetProjectStatus.ProjectNotFound => NotFound(),
                _ => ServerError(response.Exception)
            };
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> CreateProjectAsync([FromBody] CreateProjectRequest request, CancellationToken cancellationToken)
        {
            CreateProjectResponse response = await _manager.CreateProjectAsync(request, cancellationToken);

            return response.Status switch
            {
                CreateProjectStatus.Success => CreatedAtRoute("GetProject", new { id = response.Data }, new { ProjectId = response.Data }),
                CreateProjectStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                CreateProjectStatus.DuplicateProject => Conflict(),
                _ => ServerError(response.Exception)
            };
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateProjectAsync(int id, [FromBody] UpdateProjectRequest request, CancellationToken cancellationToken)
        {
            if (id != request.ProjectId)
            {
                ModelState.AddModelError(nameof(request.ProjectId), "The request ID must match the route ID.");
                return ValidationProblem(ModelState);
            }

            UpdateProjectResponse response = await _manager.UpdateProjectAsync(request, cancellationToken);

            return response.Status switch
            {
                UpdateProjectStatus.Success => NoContent(),
                UpdateProjectStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                UpdateProjectStatus.ProjectNotFound => NotFound(),
                _ => ServerError(response.Exception)
            };
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteProjectAsync(int id, CancellationToken cancellationToken)
        {
            DeleteProjectResponse response = await _manager.DeleteProjectAsync(new DeleteProjectRequest { ProjectId = id }, cancellationToken);

            return response.Status switch
            {
                DeleteProjectStatus.Success => NoContent(),
                DeleteProjectStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                DeleteProjectStatus.ProjectNotFound or DeleteProjectStatus.AlreadyDeleted => NotFound(),
                _ => ServerError(response.Exception)
            };
        }

        private IActionResult ServerError(System.Exception exception)
        {
            _logger.LogError(exception, "Project operation failed.");
            return Problem();
        }
    }
}
