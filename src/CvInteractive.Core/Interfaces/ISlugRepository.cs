using CvInteractive.Core.Entities;

namespace CvInteractive.Core.Interfaces;

public interface ISlugRepository
{
    Task<IEnumerable<Slug>> GetAllAsync();
    Task<Slug?> GetByValueAsync(string slugValue);
    Task<Slug?> GetByIdAsync(int id);
    Task<Slug> CreateAsync(Slug slug);
    Task UpdateAsync(Slug slug);
    Task DeleteAsync(int id);
    Task<bool> IncrementEntryCountAsync(string slugValue);
}
