using System.ComponentModel.DataAnnotations;

namespace Web.API.DTOs
{
    public class LoginRequestDto
    {
        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = null!;

        [Required, MinLength(4)]
        public string Password { get; set; } = null!;
    }
}
