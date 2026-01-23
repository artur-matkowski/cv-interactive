using CvInteractive.Core.Entities;
using CvInteractive.Core.Interfaces;
using CvInteractive.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Infrastructure.Repositories;

public class AdminConfigRepository : IAdminConfigRepository
{
    private readonly AppDbContext _context;

    public AdminConfigRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string?> GetValueAsync(string key)
    {
        var config = await _context.AdminConfigs
            .FirstOrDefaultAsync(c => c.Key == key);
        return config?.Value;
    }

    public async Task SetValueAsync(string key, string value)
    {
        var config = await _context.AdminConfigs
            .FirstOrDefaultAsync(c => c.Key == key);

        if (config == null)
        {
            config = new AdminConfig { Key = key, Value = value };
            _context.AdminConfigs.Add(config);
        }
        else
        {
            config.Value = value;
            config.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<AdminConfig>> GetAllAsync()
    {
        return await _context.AdminConfigs.ToListAsync();
    }
}
