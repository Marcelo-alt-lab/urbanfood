namespace Urbanfood.Platform.Logistics.Domain.Model;

public enum RiderError
{
    None,
    RiderNotFound,
    VehiculePlateAlreadyRegistered,
    InvalidRiderData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}