using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;
using Prothia.API.Workshop.Application.CommandServices;
using Prothia.API.Workshop.Application.QueryServices;
using Prothia.API.Workshop.Domain.Model.Commands;
using Prothia.API.Workshop.Domain.Model.Queries;
using Prothia.API.Workshop.Domain.Model.ValueObjects;
using Prothia.API.Workshop.Interfaces.Rest.Resources;
using Prothia.API.Workshop.Interfaces.Rest.Transform;

namespace Prothia.API.Workshop.Interfaces.Rest;

/// <summary>
/// REST API controller for managing mechanical and structural fatigue alerts within a clinic workshop.
/// </summary>
/// <param name="mechanicalAlertCommandService">The command service for creating and resolving mechanical alerts.</param>
/// <param name="mechanicalAlertQueryService">The query service for retrieving mechanical alerts.</param>
/// <param name="currentUser">The service providing context about the currently authenticated user and their clinic.</param>
/// <param name="errorLocalizer">The localizer for domain error messages.</param>
/// <param name="problemDetailsFactory">The factory for generating standardized HTTP problem details responses.</param>

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Tags("Available Mechanical Alerts Endpoints.")]
public class MechanicalAlertsController(
    IMechanicalAlertCommandService mechanicalAlertCommandService,
    IMechanicalAlertQueryService mechanicalAlertQueryService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpPost]
    [Authorize(Roles = $"{nameof(ERole.Technician)},{nameof(ERole.ClinicalProfessional)}")]
    [EndpointSummary("Create a mechanical fatigue alert")]
    [EndpointDescription("Registers a new mechanical or structural fatigue alert for a prosthesis in the clinic's workshop fleet. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(MechanicalAlertResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateMechanicalAlert([FromBody] CreateMechanicalAlertResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateMechanicalAlertCommandFromResourceAssembler.ToCommandFromResource(resource) with
        {
            ClinicalProfessionalId = currentUser.ClinicOwnerUserId
        };
        var result = await mechanicalAlertCommandService.Handle(command, cancellationToken);

        return WorkshopActionResultAssembler.ToActionResultFromMechanicalAlertResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdAlert => CreatedAtAction(nameof(GetMechanicalAlertById), new { id = createdAlert.Id.Value },
                MechanicalAlertResourceFromEntityAssembler.ToResourceFromEntity(createdAlert))
        );
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.Technician)},{nameof(ERole.ClinicalProfessional)}")]
    [EndpointSummary("Get all mechanical alerts")]
    [EndpointDescription("Retrieves mechanical fatigue alerts scoped to the authenticated clinic's workshop fleet, with optional query filters for prosthesisId and status (Pending or Resolved). Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(IEnumerable<MechanicalAlertResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMechanicalAlerts([FromQuery] int? prosthesisId = null,
        [FromQuery] string? status = null, CancellationToken cancellationToken = default)
    {
        if (prosthesisId is <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "prosthesisId must be greater than zero.");
        }

        var clinicOwnerId = currentUser.ClinicOwnerUserId;
        if (clinicOwnerId is null)
            return Ok(Array.Empty<MechanicalAlertResource>());

        MechanicalAlertStatus? parsedStatus = Request.Query.ContainsKey(nameof(status))
            ? EnumConversions.Parse<MechanicalAlertStatus>(status, nameof(status))
            : null;

        var query = new GetAllMechanicalAlertsQuery(prosthesisId, parsedStatus);
        var alerts = await mechanicalAlertQueryService.Handle(query, cancellationToken);
        var scoped = alerts.Where(a => a.ClinicalProfessionalId == clinicOwnerId.Value);
        return Ok(scoped.Select(MechanicalAlertResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.Technician)},{nameof(ERole.ClinicalProfessional)}")]
    [EndpointSummary("Get a mechanical alert by ID")]
    [EndpointDescription("Retrieves a specific mechanical alert by its unique identifier within the authenticated clinic's workshop scope. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(MechanicalAlertResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMechanicalAlertById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Mechanical alert id must be greater than zero.");
        }

        var alert = await mechanicalAlertQueryService.Handle(new GetMechanicalAlertByIdQuery(id), cancellationToken);
        if (alert is not null &&
            (currentUser.ClinicOwnerUserId is null || alert.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only access mechanical alerts belonging to your clinic.");
        }

        return WorkshopActionResultAssembler.ToActionResultFromGetMechanicalAlertByIdResult(
            this,
            alert,
            _errorLocalizer,
            _problemDetailsFactory,
            foundAlert => Ok(MechanicalAlertResourceFromEntityAssembler.ToResourceFromEntity(foundAlert))
        );
    }

    [HttpPut("{id:int}/resolutions")]
    [Authorize(Roles = nameof(ERole.Technician))]
    [EndpointSummary("Resolve a pending mechanical alert")]
    [EndpointDescription("Marks a pending mechanical fatigue alert as resolved after workshop inspection or component replacement. Authorized role: Technician.")]
    [ProducesResponseType(typeof(MechanicalAlertResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ResolveMechanicalAlert(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Mechanical alert id must be greater than zero.");
        }

        var existing = await mechanicalAlertQueryService.Handle(new GetMechanicalAlertByIdQuery(id), cancellationToken);
        if (existing is not null &&
            (currentUser.ClinicOwnerUserId is null || existing.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only resolve mechanical alerts belonging to your clinic.");
        }

        var result = await mechanicalAlertCommandService.Handle(new SolveMechanicalAlertCommand(id),
            cancellationToken);

        return WorkshopActionResultAssembler.ToActionResultFromMechanicalAlertResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            resolvedAlert => Ok(MechanicalAlertResourceFromEntityAssembler.ToResourceFromEntity(resolvedAlert))
        );
    }
}
