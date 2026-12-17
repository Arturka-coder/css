using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;
using WebLabs.DAL.Interfaces;

namespace WebLabs.DAL.Implementations;

public class EFMaterialsRepository : IMaterialsRepository
{
    private readonly ApplicationDbContext _context;

    public EFMaterialsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Material>> GetAllAsync() =>
        await _context.Materials.Include(m => m.Directory).OrderBy(m => m.Id).ToListAsync();

    public async Task<Material?> GetByIdAsync(int id) =>
        await _context.Materials.Include(m => m.Directory).FirstOrDefaultAsync(m => m.Id == id);

    public async Task SaveAsync(Material entity)
    {
        if (entity.Id == 0)
            _context.Materials.Add(entity);
        else
            _context.Entry(entity).State = EntityState.Modified;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Materials.FindAsync(id);
        if (entity is null) return;

        _context.Materials.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
