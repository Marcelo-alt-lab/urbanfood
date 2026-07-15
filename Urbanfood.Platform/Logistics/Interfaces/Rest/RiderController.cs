using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;
using Urbanfood.Platform.Logistics.Application.CommandServices;
using Urbanfood.Platform.Logistics.Application.Internal.CommandServices;
using Urbanfood.Platform.Logistics.Application.QueryServices;
using Urbanfood.Platform.Logistics.Domain.Model.Queries;
using Urbanfood.Platform.Logistics.Interfaces.Rest.Resources;
using Urbanfood.Platform.Logistics.Interfaces.Rest.Transform;
using Urbanfood.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Urbanfood.Platform.Shared.Resources.Errors;

namespace Urbanfood.Platform.Logistics.Interfaces.Rest;

[ApiController]
[Route("api/v1/riders")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Rider Endpoints")]
public class RiderController(
    IRiderCommandService riderCommandService,
    IRiderQueryService riderQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpGet("{riderId:int}")]
    [SwaggerOperation("Get Rider by Id", "Get a rider by its unique identifier.", OperationId = "GetRiderById")]
    [SwaggerResponse(200, "The rider was found and returned.", typeof(RiderResource))]
    [SwaggerResponse(404, "The rider was not found.")]
    public async Task<IActionResult> GetRiderById(int riderId)
    {
        var getRiderByIdQuery = new GetRiderByIdQuery(riderId);
        var rider = await riderQueryService.Handle(getRiderByIdQuery);

        return RiderActionResultAssembler.ToActionResultFromGetRiderByIdResult(
            this,
            rider,
            _errorLocalizer,
            _problemDetailsFactory,
            foundRider => Ok(RiderResourceFromEntityAssembler.ToResourceFromEntity(foundRider)));
    }
    
    [HttpPost]
    [SwaggerOperation("Create Rider", "Create a new rider.", OperationId = "CreateRider")]
    [SwaggerResponse(201, "The rider was created.", typeof(RiderResource))]
    [SwaggerResponse(400, "The rider was not created.")]
    public async Task<IActionResult> CreateRider(CreateRiderResource resource)
    {
        var createRiderCommand = CreateRiderCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await riderCommandService.Handle(createRiderCommand);

        return RiderActionResultAssembler.ToActionResultFromCreateRiderResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdRider => CreatedAtAction(nameof(GetRiderById), new { riderId = createdRider.Id },
                RiderResourceFromEntityAssembler.ToResourceFromEntity(createdRider))
        );
    }
}