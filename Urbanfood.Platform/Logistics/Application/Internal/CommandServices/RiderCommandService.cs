using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Urbanfood.Platform.Logistics.Application.CommandServices;
using Urbanfood.Platform.Logistics.Domain.Model;
using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Logistics.Domain.Model.Commands;
using Urbanfood.Platform.Logistics.Domain.Model.Errors;
using Urbanfood.Platform.Logistics.Domain.Model.ValueObjects;
using Urbanfood.Platform.Logistics.Domain.Repositories;
using Urbanfood.Platform.Shared.Application.Model;
using Urbanfood.Platform.Shared.Domain.Repositories;
using Urbanfood.Platform.Shared.Resources.Errors;

namespace Urbanfood.Platform.Logistics.Application.Internal.CommandServices;

public class RiderCommandService(IRiderRepository riderRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer) : IRiderCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    public async Task<Result<Rider>> Handle(CreateRiderCommand command)
    {
        var plateToSearch = new VehiclePlate(command.vehiclePlate);
        var existingRider = await riderRepository.FindRiderByVehiclePlateAsync(plateToSearch);

        if (existingRider != null)
        {
            return Result<Rider>.Failure(RiderError.VehiculePlateAlreadyRegistered, "Existing rider with plate");
        }
        
        var rider = new Rider(command);
        try
        {
            await riderRepository.AddAsync(rider);
            await unitOfWork.CompleteAsync();
            return Result<Rider>.Success(rider);
        }
        catch (OperationCanceledException)
        {
            return Result<Rider>.Failure(RiderError.OperationCancelled,
                _localizer[nameof(RiderError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Rider>.Failure(RiderError.DatabaseError,
                _localizer[nameof(RiderError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Rider>.Failure(RiderError.InternalServerError,
                _localizer[nameof(RiderError.InternalServerError)]);
        }
    }
}