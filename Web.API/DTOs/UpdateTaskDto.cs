using Web.API.Domain.Enums;
using TaskStatus = Web.API.Domain.Enums.TaskStatus;

namespace Web.API.DTOs
{
    public class UpdateTaskDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskStatus? Status { get; set; }
        public TaskPriority? Priority { get; set; }
        public Guid? AssigneeId { get; set; }
        public DateTimeOffset? DueDate { get; set; }
    }
}
