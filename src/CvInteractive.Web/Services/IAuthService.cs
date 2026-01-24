using CvInteractive.Web.Data.Entities;

namespace CvInteractive.Web.Services;

public interface IAuthService
{
    Task<AdminUser?> ValidateCredentialsAsync(string username, string password);
    Task<bool> ChangePasswordAsync(string currentPassword, string newPassword);
}
