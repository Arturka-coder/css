using WebLabs.DAL.Entities;

namespace WebLabs.DAL.Interfaces;

public interface IDirectoriesRepository
{
    Task<List<DirectoryEntity>> GetAllAsync(bool includeMaterials = false);
    Task<DirectoryEntity?> GetByIdAsync(int id, bool includeMaterials = false);
    Task SaveAsync(DirectoryEntity entity);
    Task DeleteAsync(int id);
}
