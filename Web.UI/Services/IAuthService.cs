using Web.UI.Models;

namespace Web.UI.Services
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(string email, string password);
        Task LogoutAsync();
        Task<UserSession?> GetCurrentUserAsync();
    }
}
