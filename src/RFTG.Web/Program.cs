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

// LAN access in development: listen on all network interfaces on a fixed port,
// in addition to the localhost endpoints Aspire wires up via ASPNETCORE_URLS.
if (builder.Environment.IsDevelopment())
{
    var lanPort = builder.Configuration.GetValue("LanHttpPort", 5080);
    builder.WebHost.ConfigureKestrel(options => options.ListenAnyIP(lanPort));
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAntiforgery();

app.UseOutputCache();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
