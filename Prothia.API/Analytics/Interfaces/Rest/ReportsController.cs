using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Analytics.Application.CommandServices;
using Prothia.API.Analytics.Application.Internal.OutboundServices.ACL;
using Prothia.API.Analytics.Application.QueryServices;
using Prothia.API.Analytics.Domain.Model.Queries;
using Prothia.API.Analytics.Domain.Model.ValueObjects;
using Prothia.API.Analytics.Interfaces.Rest.Resources;
using Prothia.API.Analytics.Interfaces.Rest.Transform;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;

namespace Prothia.API.Analytics.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Tags("Available Reports Endpoints.")]
public class ReportsController(
    IClinicalReportCommandService clinicalReportCommandService,
    IClinicalReportQueryService clinicalReportQueryService,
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
    [EndpointSummary("Generate a clinical biomechanical report")]
    [EndpointDescription("Issues a formal clinical evaluation report for a patient, including evaluation period, biomechanical indicators, clinical summary, medical recommendation, and therapist registry metadata. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ClinicalReportResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateReport([FromBody] GenerateClinicalReportResource resource,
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
                    "You can only generate reports for patients registered under your clinic.");
            }
        }

        var command = GenerateClinicalReportCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await clinicalReportCommandService.Handle(command, cancellationToken);

        return AnalyticsActionResultAssembler.ToActionResultFromClinicalReportResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdReport => CreatedAtAction(nameof(GetReportById), new { id = createdReport.Id.Value },
                ClinicalReportResourceFromEntityAssembler.ToResourceFromEntity(createdReport))
        );
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get all clinical biomechanical reports")]
    [EndpointDescription("Retrieves issued clinical biomechanical reports scoped to the authenticated clinic or patient, optionally filtered by patientId. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(IEnumerable<ClinicalReportResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetReports([FromQuery] int? patientId = null,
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
                        "Patients can only access their own clinical reports.");
                }
            }
            else if (currentUser.PatientId is null)
            {
                return Ok(Array.Empty<ClinicalReportResource>());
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
                    "You can only access clinical reports for patients registered under your clinic.");
            }
        }
        else
        {
            return Ok(Array.Empty<ClinicalReportResource>());
        }

        var query = new GetAllClinicalReportsQuery(effectivePatientId is null ? null : new PatientId(effectivePatientId.Value));
        var reports = await clinicalReportQueryService.Handle(query, cancellationToken);
        if (allowedPatientIds is not null)
            reports = reports.Where(r => allowedPatientIds.Contains(r.PatientId.Value));
        return Ok(reports.Select(ClinicalReportResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get a clinical biomechanical report by ID")]
    [EndpointDescription("Retrieves a specific clinical evaluation report and its indicator breakdown by unique identifier. Authorized roles: ClinicalProfessional, Patient.")]
    [ProducesResponseType(typeof(ClinicalReportResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReportById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Clinical report id must be greater than zero.");
        }

        if (currentUser.IsPatient && currentUser.PatientId is null)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients without a linked patient record cannot access clinical reports.");
        }

        var report = await clinicalReportQueryService.Handle(new GetClinicalReportByIdQuery(id), cancellationToken);

        if (currentUser.IsPatient && (report is null || report.PatientId.Value != currentUser.PatientId!.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients can only access their own clinical reports.");
        }

        if (!currentUser.IsPatient && report is not null)
        {
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                report.PatientId.Value,
                cancellationToken);
            if (currentUser.UserId is null || ownerId != currentUser.UserId.Value)
            {
                return _problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access clinical reports for patients registered under your clinic.");
            }
        }

        return AnalyticsActionResultAssembler.ToActionResultFromGetClinicalReportByIdResult(
            this,
            report,
            _errorLocalizer,
            _problemDetailsFactory,
            foundReport => Ok(ClinicalReportResourceFromEntityAssembler.ToResourceFromEntity(foundReport))
        );
    }
}
