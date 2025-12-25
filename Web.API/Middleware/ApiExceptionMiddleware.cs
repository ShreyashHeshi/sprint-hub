using System.Net;
using System.Text.Json;
using Web.API.DTOs;

namespace Web.API.Middleware
{
    public class ApiExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Map domain exceptions to HTTP status codes
            var status = exception switch
            {
                KeyNotFoundException => StatusCodes.Status404NotFound,
                InvalidOperationException => StatusCodes.Status400BadRequest,
                ArgumentException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };
            context.Response.StatusCode = status;

            // build consistent error payload
            var error = new Dictionary<string, object>
            {
                ["Message"] = exception.Message
            };
            if (_env.IsDevelopment())
            {
                error["StackTrace"] = exception.StackTrace ?? string.Empty;
            }

            var apiResp = new ApiResponse<object>(false, null, error);
            var payload = JsonSerializer.Serialize(apiResp);
            return context.Response.WriteAsync(payload);
        }
    }

    public static class ApiExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiExceptionMiddleware(this IApplicationBuilder app)
            => app.UseMiddleware<ApiExceptionMiddleware>();
    }
}
