namespace Web.UI.DTOs
{
    public record UpdateTaskDto(
      string? Description,
      TaskStatus Status,
      DateTimeOffset? DueDate
  );
}
