using System.Security.Claims;
using CvInteractive.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CvInteractive.Web.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/auth/login", async (
            HttpContext httpContext,
            IAuthService authService) =>
        {
            string? password = null;

            // Accept both JSON and form data
            if (httpContext.Request.HasJsonContentType())
            {
                try
                {
                    var request = await httpContext.Request.ReadFromJsonAsync<LoginRequest>();
                    password = request?.Password;
                }
                catch
                {
                    return Results.Redirect("/login?error=1");
                }
            }
            else if (httpContext.Request.HasFormContentType)
            {
                var form = await httpContext.Request.ReadFormAsync();
                password = form["password"].FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return Results.Redirect("/login?error=1");
            }

            // Single admin user - username is always "admin"
            var user = await authService.ValidateCredentialsAsync("admin", password);
            if (user == null)
            {
                return Results.Redirect("/login?error=1");
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return Results.Redirect("/");
        });

        app.MapPost("/api/auth/logout", async (HttpContext httpContext) =>
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok(new { success = true });
        }).RequireAuthorization();

        app.MapGet("/logout", async (HttpContext httpContext) =>
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        });
    }
}

public record LoginRequest(string Password);
