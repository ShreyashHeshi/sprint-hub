using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Web.API.DTOs;
using Web.API.Service.Interfaces;

namespace Web.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _svc;
        private readonly ILogger<CommentController> _logger;

        public CommentController(ICommentService svc, ILogger<CommentController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> AddComment([FromBody] CreateCommentDto dto, CancellationToken ct)
        {
            try
            {
                var comment = await _svc.AddCommentAsync(dto, ct);
                var response = new ApiResponse<object>(true, comment);
                return CreatedAtAction(nameof(GetCommentsByTask), new { taskId = comment.TaskItemId }, response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, " failed: {Message}", ex.Message);
                return NotFound(new ApiResponse<object>(false, ex.Message, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { ex.Message }));
            }
        }

        [HttpGet("by-task/{taskId:guid}")]
        public async Task<IActionResult> GetCommentsByTask(Guid taskId, CancellationToken ct)
        {
            try
            {
                var comments = await _svc.GetCommentsByTaskAsync(taskId, ct);
                return Ok(new ApiResponse<object>(true, comments));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "} failed.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false,  null, new { ex.Message }));
            }
        }
    }
}
