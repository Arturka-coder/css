using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.DAL.Entities;

namespace WebLabs.Controllers;

public class AircraftController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, string? type, string? sort)
    {
        var query = db.Aircraft.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(a => a.Model.Contains(search) || (a.Manufacturer != null && a.Manufacturer.Contains(search)));
        if (!string.IsNullOrWhiteSpace(type) && type != "All") query = query.Where(a => a.Type == type);
        query = sort switch
        {
            "range" => query.OrderByDescending(a => a.FlightRange),
            "fuel" => query.OrderBy(a => a.FuelConsumption),
            "capacity" => query.OrderByDescending(a => a.PassengerCapacity),
            _ => query.OrderBy(a => a.Model)
        };
        ViewBag.Search = search;
        ViewBag.Type = type ?? "All";
        ViewBag.Sort = sort ?? "name";
        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var aircraft = await db.Aircraft.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        return aircraft is null ? NotFound() : View(aircraft);
    }

    [Authorize]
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

    [Authorize]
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

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var aircraft = await db.Aircraft.FindAsync(id);
        return aircraft is null ? NotFound() : View(aircraft);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var aircraft = await db.Aircraft.FindAsync(id);
        if (aircraft is not null) { db.Aircraft.Remove(aircraft); await db.SaveChangesAsync(); }
        TempData["Success"] = "Самолёт удалён из авиапарка.";
        return RedirectToAction(nameof(Index));
    }
}
