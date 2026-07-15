namespace Urbanfood.Platform.Logistics.Domain.Model.ValueObjects;
using System.Text.RegularExpressions;

public record VehiclePlate()
{
    public string Plate { get; init; }
    
    public VehiclePlate(string plate): this()
    {
        if (!Regex.IsMatch(plate, "^[A-Z]{3}-[0-9]{4}$"))
        {
            throw new ArgumentException("Invalid vehicle plate format");
        }
        
        Plate = plate;
    }
};