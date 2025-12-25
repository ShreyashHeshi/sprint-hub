using Web.API.Domain.Enums;
using Web.UI.Enums;
using TaskStatus = Web.API.Domain.Enums.TaskStatus;

namespace Web.API.DTOs
{
    public record TaskDto(Guid Id, string Title, string? Description, TaskStatus Status, TaskPriority Priority, Guid? AssigneeId, Guid ReporterId, Guid ProjectId, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt, DateTimeOffset? DueDate);

}
