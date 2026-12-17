using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Entities;

namespace WebLabs.DAL.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<DirectoryEntity> Directories => Set<DirectoryEntity>();
    public DbSet<Aircraft> Aircraft => Set<Aircraft>();
    public DbSet<Material> Materials => Set<Material>();
}
