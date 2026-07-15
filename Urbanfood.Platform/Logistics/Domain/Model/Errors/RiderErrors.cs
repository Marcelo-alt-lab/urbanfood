using Urbanfood.Platform.Shared.Domain.Model;

namespace Urbanfood.Platform.Logistics.Domain.Model.Errors;

public class RiderErrors
{
    public static readonly Error RiderCreationFailed =
        new("Rider.RiderCreationFailed", "An error occurred while creating the rider.");

    public static readonly Error ProfileNotFound =
        new("Rider.RiderNotFound", "The specified rider was not found.");
}