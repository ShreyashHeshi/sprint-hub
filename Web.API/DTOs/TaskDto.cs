using Web.API.Domain.Enums;
using TaskStatus = Web.API.Domain.Enums.TaskStatus;

namespace Web.API.DTOs
{
    public class TaskDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? Description { get; init; }
        public TaskStatus Status { get; init; }
        public TaskPriority Priority { get; init; }
        public Guid? AssigneeId { get; init; }
        public Guid ReporterId { get; init; }
        public Guid ProjectId { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? UpdatedAt { get; init; }
        public DateTimeOffset? DueDate { get; init; }

    }
}
