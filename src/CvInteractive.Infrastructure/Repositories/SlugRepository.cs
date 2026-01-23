using CvInteractive.Core.Entities;
using CvInteractive.Core.Interfaces;
using CvInteractive.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Infrastructure.Repositories;

public class SlugRepository : ISlugRepository
{
    private readonly AppDbContext _context;

    public SlugRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Slug>> GetAllAsync()
    {
        return await _context.Slugs
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<Slug?> GetByValueAsync(string slugValue)
    {
        return await _context.Slugs
            .FirstOrDefaultAsync(s => s.SlugValue == slugValue);
    }

    public async Task<Slug?> GetByIdAsync(int id)
    {
        return await _context.Slugs.FindAsync(id);
    }

    public async Task<Slug> CreateAsync(Slug slug)
    {
        slug.CreatedAt = DateTime.UtcNow;
        _context.Slugs.Add(slug);
        await _context.SaveChangesAsync();
        return slug;
    }

    public async Task UpdateAsync(Slug slug)
    {
        _context.Slugs.Update(slug);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var slug = await _context.Slugs.FindAsync(id);
        if (slug != null)
        {
            _context.Slugs.Remove(slug);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> IncrementEntryCountAsync(string slugValue)
    {
        var slug = await _context.Slugs
            .FirstOrDefaultAsync(s => s.SlugValue == slugValue && s.Active);

        if (slug == null || slug.IsExpired)
            return false;

        slug.CurrentEntries++;
        slug.LastAccessedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}
