using Web.API.Domain.Enums;

namespace Web.API.DTOs
{
    public class ProjectDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public ProjectStatus Status { get; init; }
        public Guid CreatedById { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? UpdatedAt { get; init; }

    }
}
