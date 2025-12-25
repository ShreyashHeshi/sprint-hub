using System.Text;
using Microsoft.AspNetCore.Mvc;
using Web.API.DTOs;
using Web.API.Repository.Interfaces;

namespace Web.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IUserRepository userRepo, ILogger<AuthController> logger)
        {
            _userRepo = userRepo;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(kvp => kvp.Value?.Errors?.Count > 0)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray());

                return BadRequest(new ApiResponse<object>(false, null, new { Errors = errors }));
            }

            try
            {
                var user = await _userRepo.GetByEmailAsync(request.Email!, ct);
                if (user is null)
                {
                    // do not expose whether email exists
                    return Unauthorized(new ApiResponse<object>(false, null, new { Error = "Invalid credentials." }));
                }

                var providedHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(request.Password));
                if (!string.Equals(providedHash, user.PasswordHash, StringComparison.Ordinal))
                {
                    return Unauthorized(new ApiResponse<object>(false, null, new { Error = "Invalid credentials." }));
                }

                var session = new UserSessionDto(
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.Role.ToString(),
                    user.CreatedAt
                );

                return Ok(new ApiResponse<UserSessionDto>(true, session, null));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(false, null, new { Error = "An unexpected error occurred." }));
            }
        }
    }
}
