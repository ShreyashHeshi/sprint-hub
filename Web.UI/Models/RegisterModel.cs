using System.ComponentModel.DataAnnotations;
using Web.UI.Enums;

namespace Web.UI.Models
{
    public class RegisterModel
    {
        [Required, MaxLength(100)]
        public string? FirstName { get; set; }

        [Required, MaxLength(100)]
        public string? LastName { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        public RoleOption Role { get; set; } = RoleOption.Developer;

        [Required, MinLength(6)]
        public string? Password { get; set; }
    }
}
