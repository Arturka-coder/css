using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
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

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    // Add Identity role tables to an existing EnsureCreated database.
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
    CREATE INDEX IF NOT EXISTS "IX_AspNetUserRoles_RoleId"
        ON "AspNetUserRoles" ("RoleId");

    CREATE TABLE IF NOT EXISTS "AspNetRoleClaims" (
        "Id" INTEGER NOT NULL CONSTRAINT "PK_AspNetRoleClaims" PRIMARY KEY AUTOINCREMENT,
        "RoleId" TEXT NOT NULL,
        "ClaimType" TEXT NULL,
        "ClaimValue" TEXT NULL,
        CONSTRAINT "FK_AspNetRoleClaims_AspNetRoles_RoleId"
            FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE
    );
    CREATE INDEX IF NOT EXISTS "IX_AspNetRoleClaims_RoleId"
        ON "AspNetRoleClaims" ("RoleId");
    """);

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    foreach (var role in new[] { "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var created = await roleManager.CreateAsync(new IdentityRole(role));
            if (!created.Succeeded)
                throw new Exception(string.Join("; ", created.Errors.Select(e => e.Description)));
        }
    }

    var email = builder.Configuration["AeroFleetAdmin:Email"] ?? "admin@aerofleet.local";
    var password = builder.Configuration["AeroFleetAdmin:Password"]
        ?? Environment.GetEnvironmentVariable("AEROFLEET_ADMIN_PASSWORD")
        ?? "AeroFleet!2026";

    var admin = await userManager.FindByEmailAsync(email);
    if (admin == null)
    {
        admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
        var created = await userManager.CreateAsync(admin, password);
        if (!created.Succeeded)
            throw new Exception("Admin creation failed: " +
                string.Join("; ", created.Errors.Select(e => e.Description)));
    }

    if (!await userManager.IsInRoleAsync(admin, "Admin"))
    {
        var assigned = await userManager.AddToRoleAsync(admin, "Admin");
        if (!assigned.Succeeded)
            throw new Exception("Admin role assignment failed: " +
                string.Join("; ", assigned.Errors.Select(e => e.Description)));
    }

    if (!db.Aircraft.Any())
    {
        db.Aircraft.AddRange(
            new Aircraft { Model = "Boeing 737-800", Type = "Passenger", Manufacturer = "Boeing", FlightRange = 5436, PassengerCapacity = 189, CargoCapacity = 20.9, FuelConsumption = 2500 },
            new Aircraft { Model = "Airbus A320neo", Type = "Passenger", Manufacturer = "Airbus", FlightRange = 6300, PassengerCapacity = 194, CargoCapacity = 21.5, FuelConsumption = 2300 },
            new Aircraft { Model = "Boeing 747-8F", Type = "Cargo", Manufacturer = "Boeing", FlightRange = 8130, PassengerCapacity = 0, CargoCapacity = 137.7, FuelConsumption = 11500 },
            new Aircraft { Model = "Antonov An-124 Ruslan", Type = "Cargo", Manufacturer = "Antonov", FlightRange = 4800, PassengerCapacity = 0, CargoCapacity = 120, FuelConsumption = 12500 },
            new Aircraft { Model = "Gulfstream G650ER", Type = "Business", Manufacturer = "Gulfstream", FlightRange = 13890, PassengerCapacity = 19, CargoCapacity = 2.5, FuelConsumption = 950 },
            new Aircraft { Model = "Bombardier Global 7500", Type = "Business", Manufacturer = "Bombardier", FlightRange = 14260, PassengerCapacity = 19, CargoCapacity = 2.5, FuelConsumption = 900 }
        );
        await db.SaveChangesAsync();
    }
}

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();