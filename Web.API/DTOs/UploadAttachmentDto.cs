using System.ComponentModel.DataAnnotations;

namespace Web.API.DTOs
{
    public class UploadAttachmentDto
    {
        [Required, MaxLength(260)]
        public string FileName { get; set; } = null!;

        [Required]
        public string FileUrl { get; set; } = null!;

        [Required]
        public Guid UploadedById { get; set; }

        [Required]
        public Guid TaskItemId { get; set; }
    }
}
