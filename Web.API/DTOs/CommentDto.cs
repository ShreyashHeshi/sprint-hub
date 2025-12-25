namespace Web.API.DTOs
{
    public class CommentDto
    {
        public Guid Id { get; init; }
        public string Content { get; init; } = string.Empty;
        public Guid AuthorId { get; init; }
        public Guid TaskItemId { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? UpdatedAt { get; init; }

    }
}
