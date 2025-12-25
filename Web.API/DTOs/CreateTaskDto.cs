using System.ComponentModel.DataAnnotations;
using Web.API.Domain.Enums;
using TaskStatus = Web.API.Domain.Enums.TaskStatus;

namespace Web.API.DTOs
{
    public class CreateTaskDto
    {
        [Required, MaxLength(250)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public TaskStatus Status { get; set; } = TaskStatus.ToDo;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public Guid? AssigneeId { get; set; }

        [Required]
        public Guid ReporterId { get; set; }

        [Required]
        public Guid ProjectId { get; set; }

        public DateTimeOffset? DueDate { get; set; }
    }
}
