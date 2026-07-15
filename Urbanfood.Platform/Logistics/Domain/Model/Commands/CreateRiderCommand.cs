namespace Urbanfood.Platform.Logistics.Domain.Model.Commands;

/// <summary>
/// Represents the command to create a new rider in the logistics domain.
/// </summary>
/// <remarks>
/// This command encapsulates the necessary information to register a rider,
/// including their assigned vehicle plate, delivery zone, and availability status.
/// </remarks>
/// <param name="vehiclePlate">
/// The vehicle plate assigned to the rider. This must adhere to a specific format (e.g., "ABC-123").
/// </param>
/// <param name="deliveryZone">
/// The zone where the rider is responsible for making deliveries.
/// It must be one of the predefined delivery zones.
/// </param>
/// <param name="isAvailable">
/// Flag indicating the rider's availability status for taking delivery assignments.
/// </param>
public record CreateRiderCommand(
    string vehiclePlate,
    string deliveryZone,
    bool isAvailable);