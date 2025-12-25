using Microsoft.AspNetCore.Components;
using Web.UI.Components.Common;
using Web.UI.Models;
using Web.UI.Routes;
using Web.UI.Services;

namespace Web.UI.Components.Layout
{
    public partial class Header : ComponentBase
    {
        [Inject] protected IAuthService AuthService { get; set; } = null!;
        [Inject] protected NavigationManager Nav { get; set; } = null!;
        [Inject] protected ILogger<Header> Logger { get; set; } = null!;

        // Receive User from parent (MainLayout)
        [Parameter]
        public UserSession? User { get; set; }

        protected SearchBox? SearchBox;
        private bool _showUserDropdown;

        protected void ToggleUserDropdown()
        {
            _showUserDropdown = !_showUserDropdown;
        }

        protected async Task Logout()
        {
            try
            {
                await AuthService.LogoutAsync();
                Nav.NavigateTo(PageRoutes.Home);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Logout failed");
            }
        }

        protected void OnOptionSelected(ChangeEventArgs e)
        {
            var value = e?.Value?.ToString();
            Logger.LogInformation("Option selected: {Option}", value);
        }

        protected void HandleSearch(string query)
        {
            Logger.LogInformation("Search query: {Query}", query);
        }
    }
}