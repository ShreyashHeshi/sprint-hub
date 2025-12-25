using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Web.UI.Models;

namespace Web.UI.Components.Common
{
    public partial class TaskDetailsModal : ComponentBase
    {
        [Parameter]
        public TaskItem? Task { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }

        protected async Task OnOverlayClick()
        {
            await OnClose.InvokeAsync();
        }

        // Keep method for future use — do not call StopPropagation here.
        protected void OnModalContentClick(MouseEventArgs e)
        {
            // markup already uses @onclick:stopPropagation="true"
        }
    }
}