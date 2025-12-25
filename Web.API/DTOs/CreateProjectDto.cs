using System.ComponentModel.DataAnnotations;
using Web.API.Domain.Enums;

namespace Web.API.DTOs
{
    public class CreateProjectDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.NotStarted;

        [Required]
        public Guid CreatedById { get; set; }

        public List<Guid>? TeamMemberIds { get; set; }
    }
}
