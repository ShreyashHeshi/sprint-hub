using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web.API.DTOs;
using Web.API.Service.Interfaces;

namespace Web.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachmentService _svc;

        public AttachmentController(IAttachmentService svc) => _svc = svc;

        [HttpPost]
        public async Task<IActionResult> UploadAttachment([FromBody] UploadAttachmentDto dto, CancellationToken ct)
        {
            try
            {
                var att = await _svc.UploadAsync(dto, ct);
                return CreatedAtAction(nameof(GetByTask), new { taskId = att.TaskItemId }, new ApiResponse<object>(true, att, null));
            }
            catch (KeyNotFoundException ex)
            {
                    return NotFound(new ApiResponse<object>(false, null, new { Error = ex.Message }));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }

        [HttpGet("by-task/{taskId:guid}")]
        public async Task<IActionResult> GetByTask(Guid taskId, CancellationToken ct)
        {
            try
            {
                var attachments = await _svc.GetByTaskAsync(taskId, ct);
                return Ok(new ApiResponse<object>(true, attachments, null));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }
    }
}
