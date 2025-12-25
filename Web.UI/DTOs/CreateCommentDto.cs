namespace Web.UI.DTOs
{
    public record CreateCommentDto(
         Guid TaskId,
         Guid AuthorId,
         string Body
     );
}
