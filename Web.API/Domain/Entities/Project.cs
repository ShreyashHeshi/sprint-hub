using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Web.API.Domain.Enums;

namespace Web.API.Domain.Entities
{
    public class Project
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public ProjectStatus Status { get; set; }

        // CreatedBy relation
        [Required]
        public Guid CreatedById { get; set; }
        [ForeignKey(nameof(CreatedById))]
        public User CreatedBy { get; set; } = null!;

        // Many-to-many with User as TeamMembers (EF Core auto join table)
        public ICollection<User> TeamMembers { get; set; } = new List<User>();

        [Required]
        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? UpdatedAt { get; set; }

        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
