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
/// REST API controller for managing prosthetic devices, telemetry statuses, and patient/clinic assignments within a clinic workshop.
/// </summary>
/// <param name="prosthesisCommandService">The command service for registering and associating prostheses.</param>
/// <param name="prosthesisQueryService">The query service for retrieving prostheses.</param>
/// <param name="currentUser">The service providing context about the currently authenticated user and their clinic.</param>
/// <param name="errorLocalizer">The localizer for domain error messages.</param>
/// <param name="problemDetailsFactory">The factory for generating standardized HTTP problem details responses.</param>

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = $"{nameof(ERole.Technician)},{nameof(ERole.ClinicalProfessional)}")]
[Tags("Available Prostheses Endpoints.")]
public class ProsthesesController(
    IProsthesisCommandService prosthesisCommandService,
    IProsthesisQueryService prosthesisQueryService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpPost]
    [EndpointSummary("Register a prosthesis in workshop inventory")]
    [EndpointDescription("Creates a new prosthesis asset record (serial number, K-level, socket/knee/foot components, cycle limits, and IMU telemetry status) in the clinic's workshop fleet. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(ProsthesisResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateProsthesis([FromBody] CreateProsthesisResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateProsthesisCommandFromResourceAssembler.ToCommandFromResource(resource) with
        {
            ClinicalProfessionalId = currentUser.ClinicOwnerUserId
        };
        var result = await prosthesisCommandService.Handle(command, cancellationToken);

        return WorkshopActionResultAssembler.ToActionResultFromProsthesisResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdProsthesis => CreatedAtAction(nameof(GetProsthesisById),
                new { id = createdProsthesis.Id.Value },
                ProsthesisResourceFromEntityAssembler.ToResourceFromEntity(createdProsthesis))
        );
    }

    [HttpGet]
    [EndpointSummary("Get all prostheses in workshop inventory")]
    [EndpointDescription("Retrieves the complete inventory of prosthetic devices and telemetry statuses belonging to the authenticated clinic's workshop. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(IEnumerable<ProsthesisResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetProstheses(CancellationToken cancellationToken = default)
    {
        var clinicOwnerId = currentUser.ClinicOwnerUserId;
        if (clinicOwnerId is null)
            return Ok(Array.Empty<ProsthesisResource>());

        var prostheses = await prosthesisQueryService.Handle(new GetAllProsthesesQuery(), cancellationToken);
        var scoped = prostheses.Where(p => p.ClinicalProfessionalId == clinicOwnerId.Value);
        return Ok(scoped.Select(ProsthesisResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a prosthesis by ID")]
    [EndpointDescription("Retrieves a single prosthesis asset and its biomechanical component specifications by unique identifier. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(ProsthesisResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProsthesisById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Prosthesis id must be greater than zero.");
        }

        var prosthesis = await prosthesisQueryService.Handle(new GetProsthesisByIdQuery(id), cancellationToken);
        if (prosthesis is not null &&
            (currentUser.ClinicOwnerUserId is null || prosthesis.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only access prostheses belonging to your clinic.");
        }

        return WorkshopActionResultAssembler.ToActionResultFromGetProsthesisByIdResult(
            this,
            prosthesis,
            _errorLocalizer,
            _problemDetailsFactory,
            foundProsthesis => Ok(ProsthesisResourceFromEntityAssembler.ToResourceFromEntity(foundProsthesis))
        );
    }

    [HttpPut("{id:int}/associations")]
    [EndpointSummary("Associate a prosthesis with a patient and clinic")]
    [EndpointDescription("Updates the patient and clinic assignment of an existing prosthesis in the workshop inventory. Authorized roles: Technician, ClinicalProfessional.")]
    [ProducesResponseType(typeof(ProsthesisResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssociateProsthesis(int id,
        [FromBody] AssociateProsthesisResource resource,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Prosthesis id must be greater than zero.");
        }

        var existing = await prosthesisQueryService.Handle(new GetProsthesisByIdQuery(id), cancellationToken);
        if (existing is not null &&
            (currentUser.ClinicOwnerUserId is null || existing.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only associate prostheses belonging to your clinic.");
        }

        var result = await prosthesisCommandService.AssociateAsync(id, resource.PatientName, resource.ClinicName,
            cancellationToken);

        return WorkshopActionResultAssembler.ToActionResultFromProsthesisResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            updatedProsthesis => Ok(ProsthesisResourceFromEntityAssembler.ToResourceFromEntity(updatedProsthesis))
        );
    }
}

public record AssociateProsthesisResource(string? PatientName, string? ClinicName);
