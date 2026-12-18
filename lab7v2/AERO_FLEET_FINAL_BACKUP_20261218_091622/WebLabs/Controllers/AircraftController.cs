using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;

namespace WebLabs.Controllers;

public class AircraftController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(
        string? search,
        string? type,
        string? sort,
        string? direction,
        int? minPassengers,
        int? maxPassengers,
        double? minCargo,
        double? maxCargo,
        double? minRange,
        double? maxRange,
        double? minFuel,
        double? maxFuel)
    {
        var query = db.Aircraft.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a =>
                a.Model.Contains(search) ||
                (a.Manufacturer != null && a.Manufacturer.Contains(search)));

        if (!string.IsNullOrWhiteSpace(type) && type != "All")
            query = query.Where(a => a.Type == type);

        if (minPassengers.HasValue)
            query = query.Where(a => a.PassengerCapacity >= minPassengers.Value);

        if (maxPassengers.HasValue)
            query = query.Where(a => a.PassengerCapacity <= maxPassengers.Value);

        if (minCargo.HasValue)
            query = query.Where(a => a.CargoCapacity >= minCargo.Value);

        if (maxCargo.HasValue)
            query = query.Where(a => a.CargoCapacity <= maxCargo.Value);

        if (minRange.HasValue)
            query = query.Where(a => a.FlightRange >= minRange.Value);

        if (maxRange.HasValue)
            query = query.Where(a => a.FlightRange <= maxRange.Value);

        if (minFuel.HasValue)
            query = query.Where(a => a.FuelConsumption >= minFuel.Value);

        if (maxFuel.HasValue)
            query = query.Where(a => a.FuelConsumption <= maxFuel.Value);

        bool desc = direction == "desc";

        query = (sort, desc) switch
        {
            ("range", false) => query.OrderBy(a => a.FlightRange),
            ("range", true) => query.OrderByDescending(a => a.FlightRange),

            ("passengers", false) => query.OrderBy(a => a.PassengerCapacity),
            ("passengers", true) => query.OrderByDescending(a => a.PassengerCapacity),

            ("cargo", false) => query.OrderBy(a => a.CargoCapacity),
            ("cargo", true) => query.OrderByDescending(a => a.CargoCapacity),

            ("fuel", false) => query.OrderBy(a => a.FuelConsumption),
            ("fuel", true) => query.OrderByDescending(a => a.FuelConsumption),

            ("type", false) => query.OrderBy(a => a.Type).ThenBy(a => a.Model),
            ("type", true) => query.OrderByDescending(a => a.Type).ThenBy(a => a.Model),

            ("name", true) => query.OrderByDescending(a => a.Model),
            _ => query.OrderBy(a => a.Model)
        };

        ViewBag.Search = search;
        ViewBag.Type = type ?? "All";
        ViewBag.Sort = sort ?? "name";
        ViewBag.Direction = direction ?? "asc";

        ViewBag.MinPassengers = minPassengers;
        ViewBag.MaxPassengers = maxPassengers;
        ViewBag.MinCargo = minCargo;
        ViewBag.MaxCargo = maxCargo;
        ViewBag.MinRange = minRange;
        ViewBag.MaxRange = maxRange;
        ViewBag.MinFuel = minFuel;
        ViewBag.MaxFuel = maxFuel;

        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var aircraft = await db.Aircraft.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        return aircraft is null ? NotFound() : View(aircraft);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new Aircraft());

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Create(Aircraft aircraft)
    {
        if (!ModelState.IsValid) return View(aircraft);

        db.Aircraft.Add(aircraft);
        await db.SaveChangesAsync();

        TempData["Success"] = "Самолёт добавлен в авиапарк.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var aircraft = await db.Aircraft.FindAsync(id);
        return aircraft is null ? NotFound() : View(aircraft);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Edit(int id, Aircraft aircraft)
    {
        if (id != aircraft.Id) return BadRequest();
        if (!ModelState.IsValid) return View(aircraft);

        db.Aircraft.Update(aircraft);
        await db.SaveChangesAsync();

        TempData["Success"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var aircraft = await db.Aircraft.FindAsync(id);
        return aircraft is null ? NotFound() : View(aircraft);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var aircraft = await db.Aircraft.FindAsync(id);

        if (aircraft is not null)
        {
            db.Aircraft.Remove(aircraft);
            await db.SaveChangesAsync();
        }

        TempData["Success"] = "Самолёт удалён из авиапарка.";
        return RedirectToAction(nameof(Index));
    }
}

