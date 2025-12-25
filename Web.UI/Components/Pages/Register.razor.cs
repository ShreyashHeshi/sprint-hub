using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Web.UI.DTOs;
using Web.UI.Enums;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;
using Web.UI.Components.Common;

namespace Web.UI.Components.Pages
{
    public partial class Register : ComponentBase
    {
        [Inject] protected ApiClient Api { get; set; } = null!;
        [Inject] protected NavigationManager Nav { get; set; } = null!;
        [Inject] protected ILogger<Register> Logger { get; set; } = null!;

        protected RegisterModel Model { get; set; } = new();
        protected bool IsBusy;

        protected IEnumerable<RoleOption> Roles => Enum.GetValues(typeof(RoleOption)).Cast<RoleOption>();

        // minimal alert refs
        protected AlertSuccess? AlertSuccess;
        protected AlertError? AlertError;

        protected async Task OnValidSubmitAsync()
        {
            IsBusy = true;
            try
            {
                var req = new
                {
                    FirstName = Model.FirstName,
                    LastName = Model.LastName,
                    Email = Model.Email,
                    Role = (int)Model.Role,
                    Password = Model.Password
                };

              
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Register failed");
                ShowError("Registration failed: " + ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        protected void OnInvalidSubmit(EditContext context)
        {
            ShowError("Please fix validation errors and try again.");
        }

        private void ShowSuccess(string message)
        {
            AlertError?.DismissAlert();
            AlertSuccess?.Show(message);
        }

        private void ShowError(string message)
        {
            AlertSuccess?.DismissAlert();
            AlertError?.Show(message);
        }
    }
}
