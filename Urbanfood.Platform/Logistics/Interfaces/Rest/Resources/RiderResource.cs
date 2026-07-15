namespace Urbanfood.Platform.Logistics.Interfaces.Rest.Resources;

/// <summary>
/// Represents a delivery rider resource with information about their identification, vehicle, availability, and delivery zone.
/// </summary>
public record RiderResource(int Id, string VehiclePlate, bool IsAvailable, string DeliveryZone);