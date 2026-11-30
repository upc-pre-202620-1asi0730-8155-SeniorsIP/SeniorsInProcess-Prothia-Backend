using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Application.CommandServices;
using Prothia.API.Monitoring.Application.Internal.Acl;
using Prothia.API.Monitoring.Application.QueryServices;
using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Monitoring.Domain.Model.Queries;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;
using Prothia.API.Monitoring.Interfaces.Rest.Transform;
using Prothia.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;


namespace Prothia.API.Monitoring.Interfaces;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Available Alerts Endpoints.")]
public class AlertsController(
    IAlertCommandService alertCommandService,
    IAlertQueryService alertQueryService,
    ExternalPatientService externalPatientService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpPost]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Create a biomechanical alert")]
    [EndpointDescription("Registers a new biomechanical deviation alert for a patient. Authorized roles: ClinicalProfessional (for patients in their clinic) and Patient (for their own linked patient record).")]
    [ProducesResponseType(typeof(AlertResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateAlert([FromBody] CreateAlertResource resource,
        CancellationToken cancellationToken)
    {
        if (currentUser.IsPatient && (currentUser.PatientId is null || resource.PatientId != currentUser.PatientId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients can only create alerts for their own patient record.");
        }

        if (!currentUser.IsPatient && currentUser.UserId is not null)
        {
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                resource.PatientId,
                cancellationToken);
            if (ownerId.HasValue && ownerId.Value != currentUser.UserId.Value)
            {
                return _problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only create alerts for patients registered under your clinic.");
            }
        }

        var command = CreateAlertCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await alertCommandService.Handle(command, cancellationToken);

        return MonitoringActionResultAssembler.ToActionResultFromAlertResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdAlert => CreatedAtAction(nameof(GetAlertById), new { id = createdAlert.Id.Value },
                AlertResourceFromEntityAssembler.ToResourceFromEntity(createdAlert))
        );
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get all biomechanical alerts")]
    [EndpointDescription("Retrieves biomechanical alerts scoped to the authenticated clinic or patient. Supports optional query filtering by patientId and alert status (Pending or Resolved). Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(IEnumerable<AlertResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAlerts([FromQuery] int? patientId = null,
        [FromQuery] string? status = null, CancellationToken cancellationToken = default)
    {
        if (patientId is <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "patientId must be greater than zero.");
        }

        EAlertStatus? parsedStatus = Request.Query.ContainsKey(nameof(status))
            ? EnumConversions.Parse<EAlertStatus>(status, nameof(status))
            : null;

        int? effectivePatientId = patientId;
        IReadOnlySet<int>? allowedPatientIds = null;
        if (currentUser.IsPatient)
        {
            if (patientId.HasValue)
            {
                if (currentUser.PatientId is null || patientId.Value != currentUser.PatientId.Value)
                {
                    return _problemDetailsFactory.CreateStatusProblemDetails(
                        this,
                        StatusCodes.Status403Forbidden,
                        "Forbidden",
                        "Patients can only access their own alerts.");
                }
            }
            else if (currentUser.PatientId is null)
            {
                return Ok(Array.Empty<AlertResource>());
            }

            effectivePatientId = currentUser.PatientId;
        }
        else if (currentUser.UserId is not null)
        {
            allowedPatientIds = await externalPatientService.FetchPatientIdsByClinicalProfessionalIdAsync(
                currentUser.UserId.Value,
                cancellationToken);
            if (patientId.HasValue && !allowedPatientIds.Contains(patientId.Value))
            {
                return _problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access alerts for patients registered under your clinic.");
            }
        }
        else
        {
            return Ok(Array.Empty<AlertResource>());
        }

        var query = new GetAllAlertsQuery(
            effectivePatientId is null ? null : new PatientId(effectivePatientId.Value),
            parsedStatus);
        var alerts = await alertQueryService.Handle(query, cancellationToken);
        if (allowedPatientIds is not null)
            alerts = alerts.Where(a => allowedPatientIds.Contains(a.PatientId.Value));
        return Ok(alerts.Select(AlertResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get a biomechanical alert by ID")]
    [EndpointDescription("Retrieves a single biomechanical alert by its unique identifier, enforcing clinic ownership or patient record ownership. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(AlertResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAlertById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Alert id must be greater than zero.");
        }

        if (currentUser.IsPatient && currentUser.PatientId is null)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients without a linked patient record cannot access alerts.");
        }

        var alert = await alertQueryService.Handle(new GetAlertByIdQuery(id), cancellationToken);

        if (currentUser.IsPatient && (alert is null || alert.PatientId.Value != currentUser.PatientId!.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients can only access their own alerts.");
        }

        if (!currentUser.IsPatient && alert is not null)
        {
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                alert.PatientId.Value,
                cancellationToken);
            if (currentUser.UserId is null || ownerId != currentUser.UserId.Value)
            {
                return _problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access alerts for patients registered under your clinic.");
            }
        }

        return MonitoringActionResultAssembler.ToActionResultFromGetAlertByIdResult(
            this,
            alert,
            _errorLocalizer,
            _problemDetailsFactory,
            foundAlert => Ok(AlertResourceFromEntityAssembler.ToResourceFromEntity(foundAlert))
        );
    }

    [HttpPut("{id:int}/resolutions")]
    [Authorize(Roles = nameof(ERole.ClinicalProfessional))]
    [EndpointSummary("Resolve a pending biomechanical alert")]
    [EndpointDescription("Records a resolution for a pending biomechanical alert and sets its resolvedAt timestamp. Authorized role: ClinicalProfessional (must own the patient's clinic record).")]
    [ProducesResponseType(typeof(AlertResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ResolveAlert(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Alert id must be greater than zero.");
        }

        var existing = await alertQueryService.Handle(new GetAlertByIdQuery(id), cancellationToken);
        if (existing is not null)
        {
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                existing.PatientId.Value,
                cancellationToken);
            if (currentUser.UserId is null || ownerId != currentUser.UserId.Value)
            {
                return _problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only resolve alerts for patients registered under your clinic.");
            }
        }

        var result = await alertCommandService.Handle(new SolveAlertCommand(id), cancellationToken);

        return MonitoringActionResultAssembler.ToActionResultFromAlertResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            resolvedAlert => Ok(AlertResourceFromEntityAssembler.ToResourceFromEntity(resolvedAlert))
        );
    }
}
