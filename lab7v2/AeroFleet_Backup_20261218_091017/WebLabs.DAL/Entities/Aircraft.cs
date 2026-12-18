using System.ComponentModel.DataAnnotations;

namespace WebLabs.DAL.Entities;

public class Aircraft
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Type { get; set; } = "Passenger";

    [Range(100, 30000)]
    public double FlightRange { get; set; }

    [Range(0, 1000)]
    public int PassengerCapacity { get; set; }

    [Range(0, 500)]
    public double CargoCapacity { get; set; }

    [Range(0, 100000)]
    public double FuelConsumption { get; set; }

    [StringLength(80)]
    public string? Manufacturer { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}
