using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Logistics.Interfaces.Rest.Resources;

namespace Urbanfood.Platform.Logistics.Interfaces.Rest.Transform;

public static class RiderResourceFromEntityAssembler
{
    public static RiderResource ToResourceFromEntity(Rider entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "Rider entity cannot be null.");
        }
        
        return new RiderResource(
            entity.Id,
            entity.VehiclePlate.Plate,
            entity.IsAvailable,
            entity.EDeliveryZone.ToString()
        );
    }
}