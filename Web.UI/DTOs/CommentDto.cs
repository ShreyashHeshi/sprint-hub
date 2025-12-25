namespace Web.UI.DTOs
{
    public record CommentDto(
         Guid Id,
         Guid TaskId,
         Guid AuthorId,
         string Body,
         DateTimeOffset CreatedAt
     );
}
