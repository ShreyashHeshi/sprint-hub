using System.ComponentModel.DataAnnotations;
using Web.API.Domain.Enums;

namespace Web.API.DTOs
{
    public class UpdateUserDto
    {
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        public Role? Role { get; set; }

        [MinLength(6)]
        public string? Password { get; set; }
    }
}
