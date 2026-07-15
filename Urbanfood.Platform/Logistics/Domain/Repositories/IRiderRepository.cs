using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Logistics.Domain.Model.ValueObjects;
using Urbanfood.Platform.Shared.Domain.Repositories;

namespace Urbanfood.Platform.Logistics.Domain.Repositories;

public interface IRiderRepository : IBaseRepository<Rider>
{
    Task<Rider> FindRiderByVehiclePlateAsync(VehiclePlate plate);
}