using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.API.Domain.Entities
{
    public class Attachment
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(260)]
        public string FileName { get; set; } = null!;

        [Required]
        public string FileUrl { get; set; } = null!;

        [Required]
        public Guid UploadedById { get; set; }
        [ForeignKey(nameof(UploadedById))]
        public User UploadedBy { get; set; } = null!;

        [Required]
        public Guid TaskItemId { get; set; }
        [ForeignKey(nameof(TaskItemId))]
        public TaskItem TaskItem { get; set; } = null!;

        [Required]
        public DateTimeOffset CreatedAt { get; set; }
    }
}
