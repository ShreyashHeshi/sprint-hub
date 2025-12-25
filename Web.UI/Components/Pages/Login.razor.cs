using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using Web.UI.Routes;
using Web.UI.Services;
using Web.UI.Components.Common;

namespace Web.UI.Components.Pages
{
    // partial component - markup is in Login.razor
    public partial class Login : ComponentBase
    {
        [Inject] protected IAuthService AuthService { get; set; } = null!;
        [Inject] protected NavigationManager Nav { get; set; } = null!;
        [Inject] protected ILogger<Login> Logger { get; set; } = null!;

        protected LoginModel Model { get; set; } = new();
        protected bool IsBusy;

        // minimal alert ref
        protected AlertError? AlertError;

        protected async Task OnValidSubmitAsync()
        {
            IsBusy = true;
            try
            {
                var ok = await AuthService.LoginAsync(Model.Email!, Model.Password!);
                if (ok)
                {
                    // ensure sessionStorage write completes before navigation (short delay)
                    await Task.Delay(150);
                    Nav.NavigateTo(PageRoutes.Home);
                }
                else
                {
                    ShowError("Invalid credentials.");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Login failed");
                ShowError("Login failed. " + ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        protected void Cancel() => Nav.NavigateTo(PageRoutes.Home);

        private void ShowError(string message)
        {
            AlertError?.DismissAlert();
            AlertError?.Show(message);
        }

        public class LoginModel
        {
            [Required, EmailAddress]
            public string? Email { get; set; }

            [Required, MinLength(4)]
            public string? Password { get; set; }
        }
    }
}
