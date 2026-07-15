using Urbanfood.Platform.Logistics.Domain.Model.Commands;
using Urbanfood.Platform.Logistics.Domain.Model.ValueObjects;
using Urbanfood.Platform.Shared.Domain.Model.ValueObjects;

namespace Urbanfood.Platform.Logistics.Domain.Model.Aggregates;

public partial class Rider 
{
    public int Id { get; }
    public bool IsAvailable { get; set; }
    public EDeliveryZone EDeliveryZone { get; set; }
    public VehiclePlate VehiclePlate { get; set; }
    
    protected Rider()
    {
    }
    
    public Rider (VehiclePlate vehiclePlate, EDeliveryZone deliveryZone, bool isAvailable)
    {
        VehiclePlate = vehiclePlate;
        EDeliveryZone = deliveryZone;
        IsAvailable = isAvailable;
    }

    public Rider(CreateRiderCommand command)
    {
        VehiclePlate = new VehiclePlate(command.vehiclePlate);
        EDeliveryZone = Enum.Parse<EDeliveryZone>(command.deliveryZone);
        IsAvailable = command.isAvailable;
    }
}