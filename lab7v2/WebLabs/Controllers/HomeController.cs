using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;
using WebLabs.Models;
using System.Diagnostics;

namespace WebLabs.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var aircraft = await db.Aircraft.AsNoTracking().ToListAsync();
        ViewBag.TotalAircraft = aircraft.Count;
        ViewBag.Passengers = aircraft.Sum(a => a.PassengerCapacity);
        ViewBag.Cargo = aircraft.Sum(a => a.CargoCapacity);
        ViewBag.AverageRange = aircraft.Count == 0 ? 0 : Math.Round(aircraft.Average(a => a.FlightRange));
        ViewBag.RecentAircraft = aircraft.OrderByDescending(a => a.FlightRange).Take(4).ToList();
        ViewBag.PassengerCount = aircraft.Count(a => a.Type == "Passenger");
        ViewBag.CargoCount = aircraft.Count(a => a.Type == "Cargo");
        ViewBag.BusinessCount = aircraft.Count(a => a.Type == "Business");
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
