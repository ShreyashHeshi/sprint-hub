using Azure;

namespace Web.API.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }
        public T? Data { get; init; }
        public object? Errors { get; init; }

        public ApiResponse(bool success, T? data = default, object? errors = null)
        {
            Success = success;
            Data = data;
            Errors = errors;
        }

        public ApiResponse() { }
    }
}
