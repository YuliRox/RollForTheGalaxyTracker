using RFTG.Web.Components;
using RFTG.Web.State;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddOutputCache();

builder.Services.AddSingleton<IGameStateService, InMemoryGameStateService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);

    // This is a LAN application served over plain HTTP, so HTTPS redirection and
    // HSTS are off by default (they would only force browsers toward a non-existent
    // HTTPS endpoint). Set EnableHttpsRedirection=true to opt back in for an
    // HTTPS-fronted deployment.
    if (app.Configuration.GetValue<bool>("EnableHttpsRedirection"))
    {
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
        app.UseHttpsRedirection();
    }
}

app.UseAntiforgery();

app.UseOutputCache();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
