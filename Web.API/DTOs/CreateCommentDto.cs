using System.ComponentModel.DataAnnotations;

namespace Web.API.DTOs
{
    public class CreateCommentDto
    {
        [Required]
        public string Content { get; set; } = null!;

        [Required]
        public Guid AuthorId { get; set; }

        [Required]
        public Guid TaskItemId { get; set; }
    }
}
