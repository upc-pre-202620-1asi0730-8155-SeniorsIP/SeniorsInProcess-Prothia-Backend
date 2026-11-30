using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Analytics.Application.Internal.OutboundServices.ACL;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Application.CommandServices;
using Prothia.API.Monitoring.Application.QueryServices;
using Prothia.API.Monitoring.Domain.Model.Queries;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;
using Prothia.API.Monitoring.Interfaces.Rest.Transform;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;


namespace Prothia.API.Monitoring.Interfaces;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Available Gait Sessions Endpoints.")]
public class GaitSessionsController(
    IGaitSessionCommandService gaitSessionCommandService,
    IGaitSessionQueryService gaitSessionQueryService,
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
    [EndpointSummary("Record a telemetry gait session")]
    [EndpointDescription("Persists a completed biomechanical gait telemetry session (duration, step count, cadence, symmetry percentage, alerts, and peak impact force in Newtons) for a patient. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(GaitSessionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecordGaitSession([FromBody] RecordGaitSessionResource resource,
        CancellationToken cancellationToken)
    {
        if (currentUser.IsPatient && (currentUser.PatientId is null || resource.PatientId != currentUser.PatientId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients can only record gait sessions for their own patient record.");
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
                    "You can only record gait sessions for patients registered under your clinic.");
            }
        }

        var command = RecordGaitSessionCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await gaitSessionCommandService.Handle(command, cancellationToken);

        return MonitoringActionResultAssembler.ToActionResultFromGaitSessionResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdSession => CreatedAtAction(nameof(GetGaitSessionById), new { id = createdSession.Id.Value },
                GaitSessionResourceFromEntityAssembler.ToResourceFromEntity(createdSession))
        );
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get all recorded gait sessions")]
    [EndpointDescription("Retrieves recorded gait telemetry sessions scoped to the authenticated clinic or patient, optionally filtered by patientId. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(IEnumerable<GaitSessionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetGaitSessions([FromQuery] int? patientId = null,
        CancellationToken cancellationToken = default)
    {
        if (patientId is <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "patientId must be greater than zero.");
        }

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
                        "Patients can only access their own gait sessions.");
                }
            }
            else if (currentUser.PatientId is null)
            {
                return Ok(Array.Empty<GaitSessionResource>());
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
                    "You can only access gait sessions for patients registered under your clinic.");
            }
        }
        else
        {
            return Ok(Array.Empty<GaitSessionResource>());
        }

        var query = new GetAllGaitSessionsQuery(effectivePatientId is null ? null : new PatientId(effectivePatientId.Value));
        var sessions = await gaitSessionQueryService.Handle(query, cancellationToken);
        if (allowedPatientIds is not null)
            sessions = sessions.Where(s => allowedPatientIds.Contains(s.PatientId.Value));
        return Ok(sessions.Select(GaitSessionResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get a gait session by ID")]
    [EndpointDescription("Retrieves the full biomechanical metrics of a single recorded gait telemetry session by unique identifier. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(GaitSessionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGaitSessionById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Gait session id must be greater than zero.");
        }

        if (currentUser.IsPatient && currentUser.PatientId is null)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients without a linked patient record cannot access gait sessions.");
        }

        var session = await gaitSessionQueryService.Handle(new GetGaitSessionByIdQuery(id), cancellationToken);

        if (currentUser.IsPatient && (session is null || session.PatientId.Value != currentUser.PatientId!.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients can only access their own gait sessions.");
        }

        if (!currentUser.IsPatient && session is not null)
        {
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                session.PatientId.Value,
                cancellationToken);
            if (currentUser.UserId is null || ownerId != currentUser.UserId.Value)
            {
                return _problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access gait sessions for patients registered under your clinic.");
            }
        }

        return MonitoringActionResultAssembler.ToActionResultFromGetGaitSessionByIdResult(
            this,
            session,
            _errorLocalizer,
            _problemDetailsFactory,
            foundSession => Ok(GaitSessionResourceFromEntityAssembler.ToResourceFromEntity(foundSession))
        );
    }
}

