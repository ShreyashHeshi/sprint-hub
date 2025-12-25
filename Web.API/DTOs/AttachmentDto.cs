namespace Web.API.DTOs
{
    public class AttachmentDto
    {
        public Guid Id { get; init; }
        public string FileName { get; init; }
        public string FileUrl { get; init; }
        public Guid UploadedById { get; init; }
        public Guid TaskItemId { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
    }
}
