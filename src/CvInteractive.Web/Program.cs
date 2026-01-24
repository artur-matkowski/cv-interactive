using CvInteractive.Web.Components;
using CvInteractive.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(
    builder.Environment.IsDevelopment() ? LogLevel.Debug : LogLevel.Information
);

// Add services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<ISlugService, InMemorySlugService>();

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("CV-Interactive starting up");

// Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Health check endpoint
app.MapGet("/api/health", () =>
{
    logger.LogDebug("Health check requested");
    return Results.Ok(new { status = "ok" });
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

logger.LogInformation("CV-Interactive ready, listening on configured ports");

app.Run();

// Make Program class accessible for tests
public partial class Program { }
