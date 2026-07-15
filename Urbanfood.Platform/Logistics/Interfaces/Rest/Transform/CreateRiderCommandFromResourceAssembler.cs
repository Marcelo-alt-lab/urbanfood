using Urbanfood.Platform.Logistics.Domain.Model.Commands;
using Urbanfood.Platform.Logistics.Interfaces.Rest.Resources;

namespace Urbanfood.Platform.Logistics.Interfaces.Rest.Transform;

public static class CreateRiderCommandFromResourceAssembler
{
    public static CreateRiderCommand ToCommandFromResource(CreateRiderResource resource)
    {
        if (resource == null)
        {
            throw new ArgumentNullException(nameof(resource), "RiderResource cannot be null.");
        }
        
        return new CreateRiderCommand(
            resource.VehiclePlate,
            resource.DeliveryZone,
            resource.IsAvailable
        );
    }
}