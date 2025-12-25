using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Pages
{
    public partial class Home : ComponentBase
    {
        [Inject] private NavigationManager Navigation { get; set; } = null!;
        [Inject] private IAuthService AuthService { get; set; } = null!;
        [Inject] private ILogger<Home> Logger { get; set; } = null!;

        protected LoginFormModel LoginModel { get; set; } = new();
        protected bool IsBusy;
        protected string? ErrorMessage;

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                CheckIfAlreadyLoggedIn();
            }
            return Task.CompletedTask;
        }

        private async void CheckIfAlreadyLoggedIn()
        {
            try
            {
                var user = await AuthService.GetCurrentUserAsync();
                if (user is not null)
                {
                    // User is already logged in, redirect to dashboard
                    Navigation.NavigateTo(PageRoutes.Dashboard, replace: true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to check user session");
            }
        }

        protected async Task OnLoginSubmitAsync()
        {
            ErrorMessage = null;
            IsBusy = true;

            try
            {
                var success = await AuthService.LoginAsync(LoginModel.Email!, LoginModel.Password!);
                
                if (success)
                {
                    // Redirect to dashboard after successful login
                    Navigation.NavigateTo(PageRoutes.Dashboard, replace: true);
                }
                else
                {
                    ErrorMessage = "Invalid email or password. Please try again.";
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Login failed");
                ErrorMessage = "An error occurred during login. Please try again later.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public class LoginFormModel
        {
            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Invalid email format")]
            public string? Email { get; set; }

            [Required(ErrorMessage = "Password is required")]
            [MinLength(4, ErrorMessage = "Password must be at least 4 characters")]
            public string? Password { get; set; }
        }
    }
}
