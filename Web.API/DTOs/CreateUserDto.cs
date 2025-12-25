using System.ComponentModel.DataAnnotations;
using Web.API.Domain.Enums;

namespace Web.API.DTOs
{
    public class CreateUserDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = null!;

        [Required]
        public Role Role { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
