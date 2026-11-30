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
[Tags("Available Threshold Profiles Endpoints.")]public class ThresholdProfilesController(
    IThresholdProfileCommandService thresholdProfileCommandService,
    IThresholdProfileQueryService thresholdProfileQueryService,
    ExternalPatientService externalPatientService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpPost]
    [Authorize(Roles = nameof(ERole.ClinicalProfessional))]
    [EndpointSummary("Create a biomechanical threshold profile")]
    [EndpointDescription("Creates a personalized telemetry alert threshold profile (maximum pelvic tilt, bilateral asymmetry tolerance, minimum cadence, and maximum impact peak) for a patient. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ThresholdProfileResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateThresholdProfile([FromBody] CreateThresholdProfileResource resource,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not null)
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
                    "You can only calibrate threshold profiles for patients registered under your clinic.");
            }
        }

        var command = CreateThresholdProfileCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await thresholdProfileCommandService.Handle(command, cancellationToken);

        return MonitoringActionResultAssembler.ToActionResultFromThresholdProfileResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdProfile => CreatedAtAction(nameof(GetThresholdProfileById), new { id = createdProfile.Id.Value },
                ThresholdProfileResourceFromEntityAssembler.ToResourceFromEntity(createdProfile))
        );
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get all biomechanical threshold profiles")]
    [EndpointDescription("Retrieves calibrated biomechanical threshold profiles scoped to the authenticated clinic or patient, optionally filtered by patientId. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(IEnumerable<ThresholdProfileResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetThresholdProfiles([FromQuery] int? patientId = null,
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
                        "Patients can only access their own threshold profiles.");
                }
            }
            else if (currentUser.PatientId is null)
            {
                return Ok(Array.Empty<ThresholdProfileResource>());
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
                    "You can only access threshold profiles for patients registered under your clinic.");
            }
        }
        else
        {
            return Ok(Array.Empty<ThresholdProfileResource>());
        }

        var query = new GetAllThresholdProfilesQuery(effectivePatientId is null ? null : new PatientId(effectivePatientId.Value));
        var profiles = await thresholdProfileQueryService.Handle(query, cancellationToken);
        if (allowedPatientIds is not null)
            profiles = profiles.Where(p => allowedPatientIds.Contains(p.PatientId.Value));
        return Ok(profiles.Select(ThresholdProfileResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get a threshold profile by ID")]
    [EndpointDescription("Retrieves a specific biomechanical threshold profile by its unique identifier. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(ThresholdProfileResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetThresholdProfileById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Threshold profile id must be greater than zero.");
        }

        if (currentUser.IsPatient && currentUser.PatientId is null)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients without a linked patient record cannot access threshold profiles.");
        }

        var profile = await thresholdProfileQueryService.Handle(new GetThresholdProfileByIdQuery(id),
            cancellationToken);

        if (currentUser.IsPatient && (profile is null || profile.PatientId.Value != currentUser.PatientId!.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients can only access their own threshold profiles.");
        }

        if (!currentUser.IsPatient && profile is not null)
        {
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                profile.PatientId.Value,
                cancellationToken);
            if (currentUser.UserId is null || ownerId != currentUser.UserId.Value)
            {
                return _problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access threshold profiles for patients registered under your clinic.");
            }
        }

        return MonitoringActionResultAssembler.ToActionResultFromGetThresholdProfileByIdResult(
            this,
            profile,
            _errorLocalizer,
            _problemDetailsFactory,
            foundProfile => Ok(ThresholdProfileResourceFromEntityAssembler.ToResourceFromEntity(foundProfile))
        );
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(ERole.ClinicalProfessional))]
    [EndpointSummary("Update a biomechanical threshold profile")]
    [EndpointDescription("Updates the calibrated telemetry trigger limits of an existing patient threshold profile. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ThresholdProfileResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateThresholdProfile(int id,
        [FromBody] UpdateThresholdProfileResource resource, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Threshold profile id must be greater than zero.");
        }

        var existing = await thresholdProfileQueryService.Handle(new GetThresholdProfileByIdQuery(id), cancellationToken);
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
                    "You can only update threshold profiles for patients registered under your clinic.");
            }
        }

        var command = UpdateThresholdProfileCommandFromResourceAssembler.ToCommandFromResource(id, resource);
        var result = await thresholdProfileCommandService.Handle(command, cancellationToken);

        return MonitoringActionResultAssembler.ToActionResultFromThresholdProfileResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            updatedProfile => Ok(ThresholdProfileResourceFromEntityAssembler.ToResourceFromEntity(updatedProfile))
        );
    }
}