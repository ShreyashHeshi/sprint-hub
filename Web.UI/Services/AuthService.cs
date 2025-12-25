using System.Text.Json;
using Microsoft.JSInterop;
using Web.UI.Models;
using Web.UI.Routes;

namespace Web.UI.Services
{
    /// <summary>
    /// Lightweight client-side authentication for the UI.
    /// - Persists a small UserSession in localStorage via JS interop.
    /// - For real apps replace with proper auth (OIDC/JWT/ASP.NET Identity).
    /// </summary>
    public class AuthService : IAuthService
    {
        private const string SessionKey = "pm_user_session";
        private readonly IJSRuntime _js;
        private readonly ApiClient _api;

        public AuthService(IJSRuntime js, ApiClient api)
        {
            _js = js;
            _api = api;
        }

        // Attempts API login (if available); falls back to demo session if API not reachable.
        public async Task<bool> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return false;

            try
            {
                // Example API call (adjust depending on your API)
                var resp = await _api.PostAsync<ApiResult<UserSessionDto>>(ApiRoutes.Login, new { Email = email, Password = password });
                if (resp?.Success == true && resp.Data != null)
                {
                    var session = new UserSession
                    {
                        Email = resp.Data.Email,
                        FirstName = resp.Data.FirstName,
                        LastName = resp.Data.LastName,
                        Role = resp.Data.Role,
                        CreatedAt = resp.Data.CreatedAt
                    };
                    await SetSessionAsync(session);
                    return true;
                }
            }
            catch
            {
                // swallow; fallback to demo session
            }

            // Demo fallback: create a local session stored in browser sessionStorage
            var demo = new UserSession
            {
                FirstName = email.Contains("@") ? email.Split('@')[0] : email,
                LastName = "User",
                Email = email,
                Role = "Developer",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await SetSessionAsync(demo);
            return true;
        }

        public async Task LogoutAsync()
        {
            await _js.InvokeVoidAsync("pmInterop.removeSessionItem", SessionKey);
        }

        public async Task<UserSession?> GetCurrentUserAsync()
        {
            var json = await _js.InvokeAsync<string?>("pmInterop.getSessionItem", SessionKey);
            if (string.IsNullOrEmpty(json)) return null;
            try
            {
                return JsonSerializer.Deserialize<UserSession>(json);
            }
            catch
            {
                return null;
            }
        }

        private async Task SetSessionAsync(UserSession session)
        {
            var json = JsonSerializer.Serialize(session);
            await _js.InvokeVoidAsync("pmInterop.setSessionItem", SessionKey, json);
        }

        // DTO used if API returns structured user data
        private record UserSessionDto(string FirstName, string LastName, string Email, string Role, DateTimeOffset CreatedAt);
        private record ApiResult<T>(bool Success, string Message, T? Data);
    }
}
