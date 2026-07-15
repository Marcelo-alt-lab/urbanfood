using Urbanfood.Platform.Logistics.Application.QueryServices;
using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Logistics.Domain.Model.Queries;
using Urbanfood.Platform.Logistics.Domain.Repositories;

namespace Urbanfood.Platform.Logistics.Application.Internal.QueryServices;

public class RiderQueryServices(IRiderRepository riderRepository) : IRiderQueryService
{
    public async Task<IEnumerable<Rider>> Handle(GetAllRidersQuery query)
    {
        return await riderRepository.ListAsync();
    }
    
    public async Task<Rider?> Handle(GetRiderByIdQuery query)
    {
        return await riderRepository.FindByIdAsync(query.Id);
    }
    
    public async Task<Rider?> Handle(GetRiderByVehiclePlateQuery query)
    {
        return await riderRepository.FindRiderByVehiclePlateAsync(query.plate);
    }
}