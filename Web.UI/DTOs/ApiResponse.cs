namespace Web.UI.DTOs
{
    public record ApiResponse<T>(
        bool Success,
        string Operation,
        string Message,
        T? Data = default,
        object? Errors = null
    );
}
