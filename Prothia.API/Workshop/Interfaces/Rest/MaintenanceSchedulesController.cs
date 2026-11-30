using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;
using Prothia.API.Workshop.Application.CommandServices;
using Prothia.API.Workshop.Application.QueryServices;
using Prothia.API.Workshop.Domain.Model.Queries;
using Prothia.API.Workshop.Interfaces.Rest.Resources;
using Prothia.API.Workshop.Interfaces.Rest.Transform;

namespace Prothia.API.Workshop.Interfaces.Rest;

/// <summary>
/// REST API controller for managing preventive and corrective prosthesis maintenance schedules within a clinic workshop.
/// </summary>
/// <param name="maintenanceScheduleCommandService">The command service for creating and completing maintenance schedules.</param>
/// <param name="maintenanceScheduleQueryService">The query service for retrieving maintenance schedules.</param>
/// <param name="currentUser">The service providing context about the currently authenticated user and their clinic.</param>
/// <param name="errorLocalizer">The localizer for domain error messages.</param>
/// <param name="problemDetailsFactory">The factory for generating standardized HTTP problem details responses.</param>

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Tags("Available Maintenance Schedules Endpoints.")]
public class MaintenanceSchedulesController(
    IMaintenanceScheduleCommandService maintenanceScheduleCommandService,
    IMaintenanceScheduleQueryService maintenanceScheduleQueryService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpPost]
    [Authorize(Roles = $"{nameof(ERole.Technician)},{nameof(ERole.ClinicalProfessional)}")]
    [EndpointSummary("Create a preventive maintenance schedule")]
    [EndpointDescription("Schedules a new preventive or corrective maintenance intervention for a prosthesis in the clinic workshop. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(MaintenanceScheduleResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateMaintenanceSchedule([FromBody] CreateMaintenanceScheduleResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateMaintenanceScheduleCommandFromResourceAssembler.ToCommandFromResource(resource) with
        {
            ClinicalProfessionalId = currentUser.ClinicOwnerUserId
        };
        var result = await maintenanceScheduleCommandService.Handle(command, cancellationToken);

        return WorkshopActionResultAssembler.ToActionResultFromMaintenanceScheduleResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdSchedule => CreatedAtAction(nameof(GetMaintenanceScheduleById),
                new { id = createdSchedule.Id.Value },
                MaintenanceScheduleResourceFromEntityAssembler.ToResourceFromEntity(createdSchedule))
        );
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.Technician)},{nameof(ERole.ClinicalProfessional)}")]
    [EndpointSummary("Get all maintenance schedules")]
    [EndpointDescription("Retrieves all scheduled and completed maintenance interventions scoped to the authenticated clinic's workshop. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(IEnumerable<MaintenanceScheduleResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMaintenanceSchedules(CancellationToken cancellationToken = default)
    {
        var clinicOwnerId = currentUser.ClinicOwnerUserId;
        if (clinicOwnerId is null)
            return Ok(Array.Empty<MaintenanceScheduleResource>());

        var schedules = await maintenanceScheduleQueryService.Handle(new GetAllMaintenanceSchedulesQuery(),
            cancellationToken);
        var scoped = schedules.Where(s => s.ClinicalProfessionalId == clinicOwnerId.Value);
        return Ok(scoped.Select(MaintenanceScheduleResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.Technician)},{nameof(ERole.ClinicalProfessional)}")]
    [EndpointSummary("Get a maintenance schedule by ID")]
    [EndpointDescription("Retrieves the details of a specific maintenance schedule by its unique identifier. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(MaintenanceScheduleResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMaintenanceScheduleById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Maintenance schedule id must be greater than zero.");
        }

        var schedule = await maintenanceScheduleQueryService.Handle(new GetMaintenanceScheduleByIdQuery(id),
            cancellationToken);
        if (schedule is not null &&
            (currentUser.ClinicOwnerUserId is null || schedule.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only access maintenance schedules belonging to your clinic.");
        }

        return WorkshopActionResultAssembler.ToActionResultFromGetMaintenanceScheduleByIdResult(
            this,
            schedule,
            _errorLocalizer,
            _problemDetailsFactory,
            foundSchedule => Ok(MaintenanceScheduleResourceFromEntityAssembler.ToResourceFromEntity(foundSchedule))
        );
    }

    [HttpPut("{id:int}/completions")]
    [Authorize(Roles = nameof(ERole.Technician))]
    [EndpointSummary("Complete a scheduled maintenance intervention")]
    [EndpointDescription("Records the completion of a scheduled workshop maintenance intervention and optionally updates technical notes. Authorized role: Technician.")]
    [ProducesResponseType(typeof(MaintenanceScheduleResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteMaintenanceSchedule(int id,
        [FromBody] CompleteMaintenanceResource? resource = null,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Maintenance schedule id must be greater than zero.");
        }

        var existing = await maintenanceScheduleQueryService.Handle(new GetMaintenanceScheduleByIdQuery(id),
            cancellationToken);
        if (existing is not null &&
            (currentUser.ClinicOwnerUserId is null || existing.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only complete maintenance schedules belonging to your clinic.");
        }

        var result = await maintenanceScheduleCommandService.CompleteAsync(id, resource?.Notes, cancellationToken);

        return WorkshopActionResultAssembler.ToActionResultFromMaintenanceScheduleResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            updatedSchedule => Ok(MaintenanceScheduleResourceFromEntityAssembler.ToResourceFromEntity(updatedSchedule))
        );
    }
}

public record CompleteMaintenanceResource(string? Notes = null);
