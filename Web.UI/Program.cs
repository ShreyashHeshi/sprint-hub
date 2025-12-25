using Web.UI.Components;
using Web.UI.Services;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register typed HttpClient for ApiClient (uses configuration or falls back to localhost)
var apiBase = builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5077/";
builder.Services.AddHttpClient<ApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBase);
});

// Application services (scoped so IJSRuntime can be injected into AuthService)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<TaskClientService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
