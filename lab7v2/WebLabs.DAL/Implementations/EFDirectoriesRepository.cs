using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;
using WebLabs.DAL.Interfaces;

namespace WebLabs.DAL.Implementations;

public class EFDirectoriesRepository : IDirectoriesRepository
{
    private readonly ApplicationDbContext _context;

    public EFDirectoriesRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DirectoryEntity>> GetAllAsync(bool includeMaterials = false)
    {
        var query = _context.Directories.AsQueryable();
        if (includeMaterials)
            query = query.Include(d => d.Materials);

        return await query.OrderBy(d => d.Id).ToListAsync();
    }

    public async Task<DirectoryEntity?> GetByIdAsync(int id, bool includeMaterials = false)
    {
        var query = _context.Directories.AsQueryable();
        if (includeMaterials)
            query = query.Include(d => d.Materials);

        return await query.FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task SaveAsync(DirectoryEntity entity)
    {
        if (entity.Id == 0)
            _context.Directories.Add(entity);
        else
            _context.Entry(entity).State = EntityState.Modified;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Directories.FindAsync(id);
        if (entity is null) return;

        _context.Directories.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
