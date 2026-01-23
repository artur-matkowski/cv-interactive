using CvInteractive.Core.Entities;

namespace CvInteractive.Core.Interfaces;

public interface IDemoRepository
{
    Task<Demo?> GetByProjectIdAsync(int projectId);
    Task<Demo> CreateAsync(Demo demo);
    Task UpdateAsync(Demo demo);
    Task DeleteByProjectIdAsync(int projectId);
}
