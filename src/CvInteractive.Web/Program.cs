using CvInteractive.Web.Components;
using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using CvInteractive.Web.Endpoints;
using CvInteractive.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(
    builder.Environment.IsDevelopment() ? LogLevel.Debug : LogLevel.Information
);

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Add services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<PasswordHasher<AdminUser>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<ISlugService, InMemorySlugService>();

// Add LLM configuration and usage services
builder.Services.AddScoped<ILlmConfigService, LlmConfigService>();
builder.Services.AddScoped<ILlmUsageService, LlmUsageService>();

// Add document storage service
builder.Services.Configure<DocumentStorageSettings>(builder.Configuration.GetSection(DocumentStorageSettings.SectionName));
builder.Services.AddSingleton<IDocumentStorageService, DocumentStorageService>();

// Add chat service with dynamic configuration
builder.Services.Configure<ChatSettings>(builder.Configuration.GetSection(ChatSettings.SectionName));
builder.Services.AddHttpClient("LlmApi");
builder.Services.AddScoped<IChatService, DynamicChatService>();

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("CV-Interactive starting up");

// Initialize database
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.InitializeAsync(scope.ServiceProvider);
}

// Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// Health check endpoint
app.MapGet("/api/health", () =>
{
    logger.LogDebug("Health check requested");
    return Results.Ok(new { status = "ok" });
});

// Auth endpoints
app.MapAuthEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

logger.LogInformation("CV-Interactive ready, listening on configured ports");

app.Run();

// Make Program class accessible for tests
public partial class Program { }
