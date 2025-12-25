using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web.API.DTOs;
using Web.API.Service.Interfaces;

namespace Web.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _svc;

        public UserController(IUserService svc)
        {
            _svc = svc;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] CreateUserDto dto, CancellationToken ct)
        {
            var user = await _svc.RegisterAsync(dto, ct);
            var response = new ApiResponse<UserDto>(true, user, null);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, response);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(Guid id, CancellationToken ct)
        {
            var user = await _svc.GetByIdAsync(id, ct);
            return Ok(new ApiResponse<UserDto>(true, user, null));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> List(CancellationToken ct)
        {
            var users = await _svc.ListAsync(ct);
            return Ok(new ApiResponse<IEnumerable<UserDto>>(true, users, null));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<object>>> Update(Guid id, [FromBody] UpdateUserDto dto, CancellationToken ct)
        {
            await _svc.UpdateAsync(id, dto, ct);
            return Ok(new ApiResponse<object>(true, new { Id = id }, null));
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
        {
            await _svc.DeleteAsync(id, ct);
            return Ok(new ApiResponse<object>(true, new { Id = id }, null));
        }
    }
}
