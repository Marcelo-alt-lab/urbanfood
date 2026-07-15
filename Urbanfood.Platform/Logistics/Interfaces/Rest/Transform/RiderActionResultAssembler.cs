using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Urbanfood.Platform.Logistics.Domain.Model;
using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Shared.Application.Model;
using Urbanfood.Platform.Shared.Resources.Errors;
using Urbanfood.Platform.Shared.Interfaces.Rest.ProblemDetails;

namespace Urbanfood.Platform.Logistics.Interfaces.Rest.Transform;

public static class RiderActionResultAssembler
{
    private static int ToStatusCodeFromRiderError(RiderError error)
    {
        return error switch
        {
            RiderError.None => 200, // OK
            RiderError.RiderNotFound => 404, // Not Found
            RiderError.VehiculePlateAlreadyRegistered => 409, // Conflict
            RiderError.InvalidRiderData => 400, // Bad Request
            RiderError.OperationCancelled => 499, // Client Closed Request (non-standard)
            RiderError.DatabaseError => 500, // Internal Server Error
            RiderError.InternalServerError => 500, // Internal Server Error
            _ => 500 // Default to Internal Server Error for unknown errors
        };
    }

    public static IActionResult ToActionResultFromCreateRiderResult(
        ControllerBase controller,
        Result<Rider> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Rider, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        
        var statusCode = ToStatusCodeFromRiderError((RiderError)result.Error);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromGetRiderByIdResult(
        ControllerBase controller,
        Rider? rider,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Rider, IActionResult> successAction)
    {
        if (rider is null)
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCodeFromRiderError(RiderError.RiderNotFound),
                RiderError.RiderNotFound, 
                errorLocalizer[nameof(RiderError.RiderNotFound)]
                );
        return successAction(rider);
    }
}