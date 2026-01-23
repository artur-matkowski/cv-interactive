using CvInteractive.Core.Entities;

namespace CvInteractive.Core.Interfaces;

public interface IAdminConfigRepository
{
    Task<string?> GetValueAsync(string key);
    Task SetValueAsync(string key, string value);
    Task<IEnumerable<AdminConfig>> GetAllAsync();
}
