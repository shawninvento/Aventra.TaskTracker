using System.Threading;
using System.Threading.Tasks;
using Aventra.TaskTracker.Core.ProjectTaskManagement;
using Aventra.TaskTracker.Core.ProjectTaskManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Aventra.TaskTracker.Api.Controllers
{
    [ApiController]
    [ProducesResponseType(400)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly IProjectTaskManager _manager;
        private readonly ILogger<TasksController> _logger;

        public TasksController(IProjectTaskManager manager, ILogger<TasksController> logger)
        {
            _manager = manager;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ProjectTaskDto[]), 200)]
        public async Task<IActionResult> GetProjectTasksAsync([FromQuery] GetProjectTasksRequest request, CancellationToken cancellationToken)
        {
            GetProjectTasksResponse response = await _manager.GetProjectTasksAsync(request, cancellationToken);

            return response.Status switch
            {
                GetProjectTasksStatus.Success => Ok(response.Data),
                GetProjectTasksStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                _ => ServerError(response.Exception)
            };
        }

        [HttpGet("{id:int}", Name = "GetProjectTask")]
        [ProducesResponseType(typeof(ProjectTaskDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetProjectTaskAsync(int id, CancellationToken cancellationToken)
        {
            GetProjectTaskResponse response = await _manager.GetProjectTaskAsync(new GetProjectTaskRequest { ProjectTaskId = id }, cancellationToken);

            return response.Status switch
            {
                GetProjectTaskStatus.Success => Ok(response.Data),
                GetProjectTaskStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                GetProjectTaskStatus.ProjectTaskNotFound => NotFound(),
                _ => ServerError(response.Exception)
            };
        }

        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> CreateProjectTaskAsync([FromBody] CreateProjectTaskRequest request, CancellationToken cancellationToken)
        {
            CreateProjectTaskResponse response = await _manager.CreateProjectTaskAsync(request, cancellationToken);

            return response.Status switch
            {
                CreateProjectTaskStatus.Success => CreatedAtRoute("GetProjectTask", new { id = response.Data }, new { ProjectTaskId = response.Data }),
                CreateProjectTaskStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                CreateProjectTaskStatus.ProjectNotFound => NotFound(),
                _ => ServerError(response.Exception)
            };
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateProjectTaskAsync(int id, [FromBody] UpdateProjectTaskRequest request, CancellationToken cancellationToken)
        {
            if (id != request.ProjectTaskId)
            {
                ModelState.AddModelError(nameof(request.ProjectTaskId), "The request ID must match the route ID.");
                return ValidationProblem(ModelState);
            }

            UpdateProjectTaskResponse response = await _manager.UpdateProjectTaskAsync(request, cancellationToken);

            return response.Status switch
            {
                UpdateProjectTaskStatus.Success => NoContent(),
                UpdateProjectTaskStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                UpdateProjectTaskStatus.ProjectTaskNotFound => NotFound(),
                _ => ServerError(response.Exception)
            };
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteProjectTaskAsync(int id, CancellationToken cancellationToken)
        {
            DeleteProjectTaskResponse response = await _manager.DeleteProjectTaskAsync(new DeleteProjectTaskRequest { ProjectTaskId = id }, cancellationToken);

            return response.Status switch
            {
                DeleteProjectTaskStatus.Success => NoContent(),
                DeleteProjectTaskStatus.ValidationFailed => BadRequest(response.ValidationErrors),
                DeleteProjectTaskStatus.ProjectTaskNotFound or DeleteProjectTaskStatus.AlreadyDeleted => NotFound(),
                _ => ServerError(response.Exception)
            };
        }

        private IActionResult ServerError(System.Exception exception)
        {
            _logger.LogError(exception, "Task operation failed.");
            return Problem();
        }
    }
}
