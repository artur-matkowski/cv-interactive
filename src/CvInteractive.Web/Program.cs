using CvInteractive.Web.Components;
using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using CvInteractive.Web.Endpoints;
using CvInteractive.Web.Services;
using CvInteractive.Web.Services.Conversation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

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

// Add slug services (database-backed replaces in-memory)
builder.Services.AddScoped<IVisitorSlugService, VisitorSlugService>();
builder.Services.AddScoped<ISlugService>(sp => sp.GetRequiredService<IVisitorSlugService>());

// Add LLM configuration, provider, and usage services
builder.Services.AddScoped<IProviderService, ProviderService>();
builder.Services.AddScoped<ILlmConfigService, LlmConfigService>();
builder.Services.AddScoped<ILlmUsageService, LlmUsageService>();

// Add document storage service
builder.Services.Configure<DocumentStorageSettings>(builder.Configuration.GetSection(DocumentStorageSettings.SectionName));
builder.Services.AddSingleton<IDocumentStorageService, DocumentStorageService>();

// Add project storage service
builder.Services.Configure<ProjectStorageSettings>(builder.Configuration.GetSection(ProjectStorageSettings.SectionName));
builder.Services.AddScoped<IProjectStorageService, ProjectStorageService>();

// Add project context service
builder.Services.AddScoped<IProjectContextService, ProjectContextService>();

// Add demo state service (singleton for cross-request state)
builder.Services.AddSingleton<IDemoStateService, DemoStateService>();

// Add action parser
builder.Services.AddSingleton<IActionParser, MarkdownActionParser>();

// Add chat service with dynamic configuration
builder.Services.Configure<ChatSettings>(builder.Configuration.GetSection(ChatSettings.SectionName));
builder.Services.AddHttpClient("LlmApi");
builder.Services.AddScoped<IChatService, DynamicChatService>();

// Add conversation management services (for phased context)
builder.Services.AddSingleton<IConversationStateService, ConversationStateService>();
builder.Services.AddSingleton<IPhaseDetectorService, PhaseDetectorService>();
builder.Services.AddScoped<ISystemPromptService, SystemPromptService>();
builder.Services.AddScoped<IProjectIndexService, ProjectIndexService>();
builder.Services.AddScoped<ISummaryService, SummaryService>();
builder.Services.AddScoped<IPhasedContextBuilder, PhasedContextBuilder>();

// Add chat orchestrator
builder.Services.AddScoped<IChatOrchestrator, ChatOrchestrator>();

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

// Serve project demos from /demos/{slug}/
var projectsPath = Path.Combine(builder.Environment.ContentRootPath, "data", "projects");
if (!Directory.Exists(projectsPath))
{
    Directory.CreateDirectory(projectsPath);
    logger.LogInformation("Created projects directory: {Path}", projectsPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(projectsPath),
    RequestPath = "/demos",
    OnPrepareResponse = ctx =>
    {
        // Security headers for demo iframes
        ctx.Context.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");
        ctx.Context.Response.Headers.Append("X-Content-Type-Options", "nosniff");

        // Cache demo files for 1 hour
        ctx.Context.Response.Headers.Append("Cache-Control", "public, max-age=3600");
    }
});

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
