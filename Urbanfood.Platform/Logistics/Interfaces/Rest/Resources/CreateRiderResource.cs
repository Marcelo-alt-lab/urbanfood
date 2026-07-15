namespace Urbanfood.Platform.Logistics.Interfaces.Rest.Resources;

public record CreateRiderResource(
    string VehiclePlate,
    string DeliveryZone,
    bool IsAvailable
);