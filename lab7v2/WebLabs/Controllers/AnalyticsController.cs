using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLabs.DAL.Data;

namespace WebLabs.Controllers;

public class AnalyticsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var aircraft = await db.Aircraft.AsNoTracking().ToListAsync();

        ViewBag.Total = aircraft.Count;
        ViewBag.Passenger = aircraft.Count(a => a.Type == "Passenger");
        ViewBag.Cargo = aircraft.Count(a => a.Type == "Cargo");
        ViewBag.Business = aircraft.Count(a => a.Type == "Business");
        ViewBag.AverageRange = aircraft.Count == 0 ? 0 : aircraft.Average(a => a.FlightRange);
        ViewBag.AveragePassengers = aircraft.Count == 0 ? 0 : aircraft.Average(a => a.PassengerCapacity);
        ViewBag.AverageCargo = aircraft.Count == 0 ? 0 : aircraft.Average(a => a.CargoCapacity);
        ViewBag.AverageFuel = aircraft.Count == 0 ? 0 : aircraft.Average(a => a.FuelConsumption);
        ViewBag.LongestRange = aircraft.OrderByDescending(a => a.FlightRange).FirstOrDefault();
        ViewBag.LowestFuel = aircraft.OrderBy(a => a.FuelConsumption).FirstOrDefault();
        ViewBag.HighestCargo = aircraft.OrderByDescending(a => a.CargoCapacity).FirstOrDefault();

        return View();
    }
}