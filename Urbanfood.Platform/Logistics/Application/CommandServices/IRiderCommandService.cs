using Urbanfood.Platform.Logistics.Domain.Model.Aggregates;
using Urbanfood.Platform.Logistics.Domain.Model.Commands;
using Urbanfood.Platform.Shared.Application.Model;

namespace Urbanfood.Platform.Logistics.Application.CommandServices;

public interface IRiderCommandService
{
    Task<Result<Rider>> Handle(CreateRiderCommand command);
}