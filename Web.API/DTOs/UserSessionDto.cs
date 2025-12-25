namespace Web.API.DTOs
{
    public class UserSessionDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }

        public UserSessionDto() { }

        public UserSessionDto(Guid id, string firstName, string lastName, string email, string role, DateTimeOffset createdAt)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Role = role;
            CreatedAt = createdAt;
        }
    }
}
