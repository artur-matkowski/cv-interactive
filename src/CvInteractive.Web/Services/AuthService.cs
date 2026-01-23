using System.Security.Claims;
using CvInteractive.Core.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CvInteractive.Web.Services;

public class AuthService
{
    private readonly IAdminConfigRepository _configRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(IAdminConfigRepository configRepository, IHttpContextAccessor httpContextAccessor)
    {
        _configRepository = configRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<bool> ValidatePasswordAsync(string password)
    {
        var storedHash = await _configRepository.GetValueAsync("AdminPasswordHash");

        if (string.IsNullOrEmpty(storedHash))
        {
            // Default password for first-time setup
            return password == "admin";
        }

        return BCrypt.Net.BCrypt.Verify(password, storedHash);
    }

    public async Task SignInAsync()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "Admin"),
            new(ClaimTypes.Role, "Administrator")
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
        };

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            await httpContext.SignInAsync(
                "CookieAuth",
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }
    }

    public async Task SignOutAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            await httpContext.SignOutAsync("CookieAuth");
        }
    }

    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}
