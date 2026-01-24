using System.Security.Claims;
using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<AdminUser> _passwordHasher;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AppDbContext context,
        PasswordHasher<AdminUser> passwordHasher,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuthService> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<AdminUser?> ValidateCredentialsAsync(string username, string password)
    {
        var user = await _context.AdminUsers
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            _logger.LogWarning("Login attempt for non-existent user: {Username}", username);
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Failed login attempt for user: {Username}", username);
            return null;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Successful login for user: {Username}", username);
        return user;
    }

    public async Task<bool> ChangePasswordAsync(string currentPassword, string newPassword)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        var username = httpContext.User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(username))
        {
            return false;
        }

        var user = await _context.AdminUsers
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            return false;
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Password change failed - incorrect current password for user: {Username}", username);
            return false;
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
        user.PasswordChangedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Password changed successfully for user: {Username}", username);
        return true;
    }
}
