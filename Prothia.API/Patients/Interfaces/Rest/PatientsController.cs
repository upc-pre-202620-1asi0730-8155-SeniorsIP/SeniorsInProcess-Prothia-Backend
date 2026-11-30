using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Patients.Application.CommandServices;
using Prothia.API.Patients.Application.QueryServices;
using Prothia.API.Patients.Domain.Model.Queries;
using Prothia.API.Patients.Domain.Model.ValueObjects;
using Prothia.API.Patients.Interfaces.Rest.Resources;
using Prothia.API.Patients.Interfaces.Rest.Transform;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;

namespace Prothia.API.Patients.Interfaces.Rest;

/// <summary>
/// Controller for managing patient-related operations, including creating new patients and retrieving patient information by ID or DNI. This controller enforces role-based authorization and provides endpoints for ClinicalProfessional, Technician, and Patient roles to interact with patient records in a secure manner.
/// </summary>
/// <param name="patientCommandService"></param>
/// <param name="patientQueryService"></param>
/// <param name="currentUser"></param>
/// <param name="errorLocalizer"></param>
/// <param name="problemDetailsFactory"></param>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Available Patients Endpoints.")]
public class PatientsController(
    IPatientCommandService patientCommandService,
    IPatientQueryService patientQueryService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;
 
    [HttpPost]
    [Authorize(Roles = nameof(ERole.ClinicalProfessional))]
    [EndpointSummary("Register a new amputee patient")]
    [EndpointDescription("Creates a clinical record for an amputee patient (DNI, age, amputation level, K-level, prosthesis code, adherence, and gait symmetry) assigned to the authenticated ClinicalProfessional. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(PatientResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePatient([FromBody] CreatePatientResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreatePatientCommandFromResourceAssembler.ToCommandFromResource(resource) with
        {
            ClinicalProfessionalId = currentUser.UserId
        };
        var result = await patientCommandService.Handle(command, cancellationToken);
 
        return PatientsActionResultAssembler.ToActionResultFromCreatePatientResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdPatient => CreatedAtAction(nameof(GetPatientById), new { id = createdPatient.Id },
                PatientResourceFromEntityAssembler.ToResourceFromEntity(createdPatient))
        );
    }
 
    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Technician)}")]
    [EndpointSummary("Get all patients or filter by DNI")]
    [EndpointDescription("Retrieves all amputee patient records belonging to the authenticated clinic, or looks up a single patient when the optional dni query parameter is provided. Authorized roles: ClinicalProfessional, Technician.")]
    [ProducesResponseType(typeof(IEnumerable<PatientResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPatients([FromQuery] string? dni = null,
        CancellationToken cancellationToken = default)
    {
        var clinicOwnerId = currentUser.ClinicOwnerUserId;
        if (!Request.Query.ContainsKey(nameof(dni)))
        {
            if (clinicOwnerId is null)
                return Ok(Array.Empty<PatientResource>());

            var patients = await patientQueryService.Handle(new GetAllPatientsQuery(), cancellationToken);
            var scopedPatients = patients.Where(p => p.ClinicalProfessionalId == clinicOwnerId.Value);
            return Ok(scopedPatients.Select(PatientResourceFromEntityAssembler.ToResourceFromEntity));
        }
 
        var patient = await patientQueryService.Handle(new GetPatientByDniQuery(new Dni(dni ?? string.Empty)),
            cancellationToken);
        if (patient is not null && (clinicOwnerId is null || patient.ClinicalProfessionalId != clinicOwnerId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only access patients registered under your clinic.");
        }

        return PatientsActionResultAssembler.ToActionResultFromGetPatientByIdResult(
            this,
            patient,
            _errorLocalizer,
            _problemDetailsFactory,
            foundPatient => Ok(PatientResourceFromEntityAssembler.ToResourceFromEntity(foundPatient))
        );
    }
 
    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Technician)},{nameof(ERole.Patient)}")]
    [EndpointSummary("Get a patient by ID")]
    [EndpointDescription("Retrieves a patient's clinical record by unique identifier, enforcing clinic ownership for staff or self-record ownership for Patient users. Authorized roles: ClinicalProfessional, Technician, Patient.")]
    [ProducesResponseType(typeof(PatientResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPatientById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Patient id must be greater than zero.");
        }

        if (currentUser.IsPatient && currentUser.PatientId != id)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Patients can only access their own patient record.");
        }

        var patient = await patientQueryService.Handle(new GetPatientByIdQuery(id), cancellationToken);

        if (!currentUser.IsPatient && patient is not null &&
            (currentUser.ClinicOwnerUserId is null || patient.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only access patients registered under your clinic.");
        }
 
        return PatientsActionResultAssembler.ToActionResultFromGetPatientByIdResult(
            this,
            patient,
            _errorLocalizer,
            _problemDetailsFactory,
            foundPatient => Ok(PatientResourceFromEntityAssembler.ToResourceFromEntity(foundPatient))
        );
    }
}
