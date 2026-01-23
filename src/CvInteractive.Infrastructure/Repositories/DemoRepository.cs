using CvInteractive.Core.Entities;
using CvInteractive.Core.Interfaces;
using CvInteractive.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Infrastructure.Repositories;

public class DemoRepository : IDemoRepository
{
    private readonly AppDbContext _context;

    public DemoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Demo?> GetByProjectIdAsync(int projectId)
    {
        return await _context.Demos
            .FirstOrDefaultAsync(d => d.ProjectId == projectId);
    }

    public async Task<Demo> CreateAsync(Demo demo)
    {
        demo.CreatedAt = DateTime.UtcNow;
        _context.Demos.Add(demo);
        await _context.SaveChangesAsync();
        return demo;
    }

    public async Task UpdateAsync(Demo demo)
    {
        _context.Demos.Update(demo);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByProjectIdAsync(int projectId)
    {
        var demo = await _context.Demos.FirstOrDefaultAsync(d => d.ProjectId == projectId);
        if (demo != null)
        {
            _context.Demos.Remove(demo);
            await _context.SaveChangesAsync();
        }
    }
}
