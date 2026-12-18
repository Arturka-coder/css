using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// A fresh SQLite database is created from the EF Core model on first launch.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

// AERO_FLEET_ROLE_SCHEMA
db.Database.ExecuteSqlRaw("""
CREATE TABLE IF NOT EXISTS "AspNetRoles" (
    "Id" TEXT NOT NULL CONSTRAINT "PK_AspNetRoles" PRIMARY KEY,
    "Name" TEXT NULL,
    "NormalizedName" TEXT NULL,
    "ConcurrencyStamp" TEXT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS "RoleNameIndex"
ON "AspNetRoles" ("NormalizedName");

CREATE TABLE IF NOT EXISTS "AspNetUserRoles" (
    "UserId" TEXT NOT NULL,
    "RoleId" TEXT NOT NULL,
    CONSTRAINT "PK_AspNetUserRoles" PRIMARY KEY ("UserId", "RoleId"),
    CONSTRAINT "FK_AspNetUserRoles_AspNetUsers_UserId"
        FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AspNetUserRoles_AspNetRoles_RoleId"
        FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "AspNetRoleClaims" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_AspNetRoleClaims" PRIMARY KEY AUTOINCREMENT,
    "RoleId" TEXT NOT NULL,
    "ClaimType" TEXT NULL,
    "ClaimValue" TEXT NULL,
    CONSTRAINT "FK_AspNetRoleClaims_AspNetRoles_RoleId"
        FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_AspNetUserRoles_RoleId"
ON "AspNetUserRoles" ("RoleId");

CREATE INDEX IF NOT EXISTS "IX_AspNetRoleClaims_RoleId"
ON "AspNetRoleClaims" ("RoleId");
""");

var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

foreach (var roleName in new[] { "Admin", "User" })
{
    if (!await roleManager.RoleExistsAsync(roleName))
    {
        var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
        if (!roleResult.Succeeded)
            throw new Exception("Не удалось создать роль " + roleName + ": " +
                string.Join("; ", roleResult.Errors.Select(e => e.Description)));
    }
}

var adminEmail = builder.Configuration["AeroFleetAdmin:Email"]
    ?? "admin@aerofleet.local";
var adminPassword = builder.Configuration["AeroFleetAdmin:Password"]
    ?? "AeroFleet!2026";

var adminUser = await userManager.FindByEmailAsync(adminEmail);

if (adminUser == null)
{
    adminUser = new ApplicationUser
    {
        UserName = adminEmail,
        Email = adminEmail,
        EmailConfirmed = true
    };

    var createResult = await userManager.CreateAsync(adminUser, adminPassword);
    if (!createResult.Succeeded)
        throw new Exception("Не удалось создать администратора: " +
            string.Join("; ", createResult.Errors.Select(e => e.Description)));
}

if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
{
    var addRoleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
    if (!addRoleResult.Succeeded)
        throw new Exception("Не удалось назначить Admin: " +
            string.Join("; ", addRoleResult.Errors.Select(e => e.Description)));
}
    if (!db.Aircraft.Any())
    {
        db.Aircraft.AddRange(
            new Aircraft { Model = "Boeing 737-800", Type = "Passenger", Manufacturer = "Boeing", FlightRange = 5436, PassengerCapacity = 189, CargoCapacity = 20.9, FuelConsumption = 2500, Description = "РЈР·РєРѕС„СЋР·РµР»СЏР¶РЅС‹Р№ РїР°СЃСЃР°Р¶РёСЂСЃРєРёР№ СЃР°РјРѕР»С‘С‚ РґР»СЏ СЃСЂРµРґРЅРµРјР°РіРёСЃС‚СЂР°Р»СЊРЅС‹С… РјР°СЂС€СЂСѓС‚РѕРІ." },
            new Aircraft { Model = "Airbus A320neo", Type = "Passenger", Manufacturer = "Airbus", FlightRange = 6300, PassengerCapacity = 194, CargoCapacity = 21.5, FuelConsumption = 2300, Description = "Р­РєРѕРЅРѕРјРёС‡РЅС‹Р№ РїСЂРµРґСЃС‚Р°РІРёС‚РµР»СЊ СЃРµРјРµР№СЃС‚РІР° A320neo." },
            new Aircraft { Model = "Boeing 747-8F", Type = "Cargo", Manufacturer = "Boeing", FlightRange = 8130, PassengerCapacity = 0, CargoCapacity = 137.7, FuelConsumption = 11500, Description = "РЁРёСЂРѕРєРѕС„СЋР·РµР»СЏР¶РЅС‹Р№ РіСЂСѓР·РѕРІРѕР№ СЃР°РјРѕР»С‘С‚ Р±РѕР»СЊС€РѕР№ РІРјРµСЃС‚РёРјРѕСЃС‚Рё." },
            new Aircraft { Model = "Antonov An-124 Ruslan", Type = "Cargo", Manufacturer = "Antonov", FlightRange = 4800, PassengerCapacity = 0, CargoCapacity = 120, FuelConsumption = 12500, Description = "РўСЏР¶С‘Р»С‹Р№ С‚СЂР°РЅСЃРїРѕСЂС‚РЅС‹Р№ СЃР°РјРѕР»С‘С‚ РґР»СЏ РєСЂСѓРїРЅРѕРіР°Р±Р°СЂРёС‚РЅС‹С… РіСЂСѓР·РѕРІ." },
            new Aircraft { Model = "Gulfstream G650ER", Type = "Business", Manufacturer = "Gulfstream", FlightRange = 13890, PassengerCapacity = 19, CargoCapacity = 2.5, FuelConsumption = 950, Description = "Р”Р°Р»СЊРЅРµРјР°РіРёСЃС‚СЂР°Р»СЊРЅС‹Р№ Р±РёР·РЅРµСЃ-РґР¶РµС‚ РїСЂРµРґСЃС‚Р°РІРёС‚РµР»СЊСЃРєРѕРіРѕ РєР»Р°СЃСЃР°." },
            new Aircraft { Model = "Bombardier Global 7500", Type = "Business", Manufacturer = "Bombardier", FlightRange = 14260, PassengerCapacity = 19, CargoCapacity = 2.5, FuelConsumption = 900, Description = "РЈР»СЊС‚СЂР°РґР°Р»СЊРЅРёР№ Р±РёР·РЅРµСЃ-РґР¶РµС‚ СЃ РїСЂРѕСЃС‚РѕСЂРЅРѕР№ РєР°Р±РёРЅРѕР№." }
        );
        db.SaveChanges();
    }
}

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();

