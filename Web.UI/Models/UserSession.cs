namespace Web.UI.Models
{
    public class UserSession
    {
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? FullName => $"{FirstName} {LastName}".Trim();
        public string? Email { get; init; }
        public string? Role { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
    }
}
