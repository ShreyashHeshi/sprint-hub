using Microsoft.AspNetCore.Mvc;
using Web.API.DTOs;
using Web.API.Service.Interfaces;

namespace Web.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _svc;
        private readonly ILogger<TaskController> _logger;

        public TaskController(ITaskService svc, ILogger<TaskController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto, CancellationToken ct)
        {
                try
            {
                var task = await _svc.CreateAsync(dto, ct);
                return CreatedAtAction(nameof(GetTask), new { id = task.Id }, new ApiResponse<object>(true, task, null));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "CreateTask failed: {Message}", ex.Message);
                return NotFound(new ApiResponse<object>(false, null, new { Error = ex.Message }));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "CreateTask failed: {Message}", ex.Message);
                return BadRequest(new ApiResponse<object>(false, null, new { Error = ex.Message }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateTask failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTask(Guid id, CancellationToken ct)
        {
            try
            {
                var task = await _svc.GetByIdAsync(id, ct);
                if (task is null)
                    return NotFound(new ApiResponse<object>(false, null, new { Error = "Task not found." }));

                return Ok(new ApiResponse<object>(true, task, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetTask failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
        {
            try
            {
                var tasks = await _svc.ListAsync(ct);
                return Ok(new ApiResponse<object>(true, tasks, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ListTasks failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateTask(Guid id, [FromBody] UpdateTaskDto dto, CancellationToken ct)
        {
            try
            {
                await _svc.UpdateAsync(id, dto, ct);
                return Ok(new ApiResponse<object>(true, new { Id = id }));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, " failed: not found.");
                return NotFound(new ApiResponse<object>(false, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteTask(Guid id, CancellationToken ct)
        {
            try
            {
                await _svc.DeleteAsync(id, ct);
                return Ok(new ApiResponse<object>(true, new { Id = id }));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "failed: not found.");
                return NotFound(new ApiResponse<object>(false, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }

        [HttpPost("{id:guid}/assign/{assigneeId:guid}")]
        public async Task<IActionResult> AssignTask(Guid id, Guid assigneeId, CancellationToken ct)
        {
            try
            {
                await _svc.AssignTaskAsync(id, assigneeId, ct);
                return Ok(new ApiResponse<object>(true, new { TaskId = id, AssigneeId = assigneeId }));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, " failed: not found.");
                return NotFound(new ApiResponse<object>(false, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }

        [HttpGet("by-project/{projectId:guid}")]
        public async Task<IActionResult> ListTasksByProject(Guid projectId, CancellationToken ct)
        {
            const string op = "ListTasksByProject";
            try
            {
                var tasks = await _svc.ListTasksByProjectAsync(projectId, ct);
                return Ok(new ApiResponse<object>(true, tasks));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }

        [HttpGet("by-user/{userId:guid}")]
        public async Task<IActionResult> ListTasksByUser(Guid userId, CancellationToken ct)
        {
            try
            {
                var tasks = await _svc.ListTasksByUserAsync(userId, ct);
                return Ok(new ApiResponse<object>(true, tasks));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }
    }
}
