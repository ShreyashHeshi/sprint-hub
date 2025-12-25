using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Web.UI.Components.Common
{
    public partial class SearchBox : ComponentBase
    {
        [Parameter] public EventCallback<string> OnSearch { get; set; }

        protected string SearchQuery { get; set; } = string.Empty;

        protected async Task PerformSearch()
        {
            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                await OnSearch.InvokeAsync(SearchQuery);
            }
        }

        protected async Task OnSearchKeyUp(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await PerformSearch();
            }
        }

        public void Focus()
        {
            _ = Task.Run(() => { /* focus logic can be added here */ });
        }
    }
}