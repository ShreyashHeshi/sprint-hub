using Web.API.Domain.Enums;

namespace Web.API.DTOs
{
    public class UpdateProjectDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public ProjectStatus? Status { get; set; }
        public List<Guid>? TeamMemberIds { get; set; }
    }
}
