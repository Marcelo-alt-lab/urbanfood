using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Logistics.Domain.Model.Queries;

namespace Urbanfood.Platform.Logistics.Application.QueryServices;

public interface IRiderQueryService
{
    Task<IEnumerable<Rider>> Handle(GetAllRidersQuery query);

    Task<Rider?> Handle(GetRiderByIdQuery query);
    
    Task<Rider?> Handle(GetRiderByVehiclePlateQuery query);
}