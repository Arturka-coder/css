using WebLabs.DAL.Entities;

namespace WebLabs.DAL.Interfaces;

public interface IMaterialsRepository
{
    Task<List<Material>> GetAllAsync();
    Task<Material?> GetByIdAsync(int id);
    Task SaveAsync(Material entity);
    Task DeleteAsync(int id);
}
