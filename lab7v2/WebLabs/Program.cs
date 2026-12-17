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
    if (!db.Aircraft.Any())
    {
        db.Aircraft.AddRange(
            new Aircraft { Model = "Boeing 737-800", Type = "Passenger", Manufacturer = "Boeing", FlightRange = 5436, PassengerCapacity = 189, CargoCapacity = 20.9, FuelConsumption = 2500, Description = "Узкофюзеляжный пассажирский самолёт для среднемагистральных маршрутов." },
            new Aircraft { Model = "Airbus A320neo", Type = "Passenger", Manufacturer = "Airbus", FlightRange = 6300, PassengerCapacity = 194, CargoCapacity = 21.5, FuelConsumption = 2300, Description = "Экономичный представитель семейства A320neo." },
            new Aircraft { Model = "Boeing 747-8F", Type = "Cargo", Manufacturer = "Boeing", FlightRange = 8130, PassengerCapacity = 0, CargoCapacity = 137.7, FuelConsumption = 11500, Description = "Широкофюзеляжный грузовой самолёт большой вместимости." },
            new Aircraft { Model = "Antonov An-124 Ruslan", Type = "Cargo", Manufacturer = "Antonov", FlightRange = 4800, PassengerCapacity = 0, CargoCapacity = 120, FuelConsumption = 12500, Description = "Тяжёлый транспортный самолёт для крупногабаритных грузов." },
            new Aircraft { Model = "Gulfstream G650ER", Type = "Business", Manufacturer = "Gulfstream", FlightRange = 13890, PassengerCapacity = 19, CargoCapacity = 2.5, FuelConsumption = 950, Description = "Дальнемагистральный бизнес-джет представительского класса." },
            new Aircraft { Model = "Bombardier Global 7500", Type = "Business", Manufacturer = "Bombardier", FlightRange = 14260, PassengerCapacity = 19, CargoCapacity = 2.5, FuelConsumption = 900, Description = "Ультрадальний бизнес-джет с просторной кабиной." }
        );
        db.SaveChanges();
    }
}

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();
