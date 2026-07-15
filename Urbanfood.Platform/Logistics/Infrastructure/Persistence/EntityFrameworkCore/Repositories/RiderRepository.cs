using Microsoft.EntityFrameworkCore;
using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Logistics.Domain.Model.ValueObjects;
using Urbanfood.Platform.Logistics.Domain.Repositories;
using Urbanfood.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Urbanfood.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Urbanfood.Platform.Logistics.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Provides the implementation for Rider-specific data access and query operations.
/// Inherits functionality from the BaseRepository, offering generic repository capabilities.
/// </summary>
public class RiderRepository(AppDbContext context) : BaseRepository<Rider>(context), IRiderRepository
{
    public async Task<Rider> FindRiderByVehiclePlateAsync(VehiclePlate plate)
    {
        return await Context.Set<Rider>().FirstOrDefaultAsync(r => r.VehiclePlate == plate);
    }
    
}