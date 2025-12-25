using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Web.API.DTOs;
using Web.API.Service.Interfaces;

namespace Web.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _svc;
        private readonly ILogger<ProjectController> _logger;

        public ProjectController(IProjectService svc, ILogger<ProjectController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectDto dto, CancellationToken ct)
        {
                        try
            {
                var project = await _svc.CreateAsync(dto, ct);
                var response = new ApiResponse<object>(true, project, null);
                return CreatedAtAction(nameof(Get), new { id = project.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "CreateProject failed: {Message}", ex.Message);
                return BadRequest(new ApiResponse<object>(false, null, new { Error = ex.Message }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateProject failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken ct)
        {
            try
            {
                var project = await _svc.GetByIdAsync(id, ct);
                if (project is null) return NotFound(new ApiResponse<object>(false, null, new { Error = "Project not found." }));

                return Ok(new ApiResponse<object>(true, project, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProject failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
        {
            try
            {
                var projects = await _svc.ListAsync(ct);
                return Ok(new ApiResponse<object>(true, projects, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ListProjects failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectDto dto, CancellationToken ct)
        {
            try
            {
                await _svc.UpdateAsync(id, dto, ct);
                return Ok(new ApiResponse<object>(true, new { Id = id }, null));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "UpdateProject failed: not found.");
                return NotFound(new ApiResponse<object>(false, null, new { Error = "Project not found." }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateProject failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            try
            {
                await _svc.DeleteAsync(id, ct);
                return Ok(new ApiResponse<object>(true, new { Id = id }, null));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "DeleteProject failed: not found.");
                return NotFound(new ApiResponse<object>(false, null, new { Error = "Project not found." }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteProject failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpPost("{projectId:guid}/users/{userId:guid}")]
        public async Task<IActionResult> AddUserToProject(Guid projectId, Guid userId, CancellationToken ct)
        {
            try
            {
                await _svc.AddUserToProjectAsync(projectId, userId, ct);
                return Ok(new ApiResponse<object>(true, new { ProjectId = projectId, UserId = userId }));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "failed: not found.");
                return NotFound(new ApiResponse<object>(false, null, new { Error = "Failed to add user" }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }

        [HttpGet("by-user/{userId:guid}")]
        public async Task<IActionResult> GetByUser(Guid userId, CancellationToken ct)
        {
            try
            {
                var projects = await _svc.GetProjectsByUserAsync(userId, ct);
                return Ok(new ApiResponse<object>(true, projects));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }
    }
}
