using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Communication.Application.CommandServices;
using Prothia.API.Communication.Application.Internal.OutboundServices.ACL;
using Prothia.API.Communication.Application.QueryServices;
using Prothia.API.Communication.Domain.Model;
using Prothia.API.Communication.Domain.Model.Queries;
using Prothia.API.Communication.Domain.Model.ValueObjects;
using Prothia.API.Communication.Interfaces.Rest.Resources;
using Prothia.API.Communication.Interfaces.Rest.Transform;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;

namespace Prothia.API.Communication.Interfaces.Rest;

/// <summary>
///     Clinical data transmissions' controller.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Tags("Available Transmissions Endpoints.")]
public class TransmissionsController(
    IClinicalTransmissionCommandService clinicalTransmissionCommandService,
    IClinicalTransmissionQueryService clinicalTransmissionQueryService,
    ExternalPatientService externalPatientService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory,
    ILogger<TransmissionsController> logger)
    : ControllerBase
{
    /// <summary>
    ///     Creates a clinical data transmission to an orthoprosthetic workshop.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = nameof(ERole.ClinicalProfessional))]
    [EndpointSummary("Create a clinical transmission to a workshop")]
    [EndpointDescription("Dispatches an authorized clinical and biomechanical dossier (shared telemetry modules, summary, and technical alignment notes) for a patient to an allied orthoprosthetic workshop. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ClinicalTransmissionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateTransmission([FromBody] CreateClinicalTransmissionResource resource,
        CancellationToken cancellationToken)
    {
        try
        {
            if (currentUser.UserId is not null)
            {
                var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                    resource.PatientId,
                    cancellationToken);
                if (ownerId.HasValue && ownerId.Value != currentUser.UserId.Value)
                {
                    return problemDetailsFactory.CreateStatusProblemDetails(
                        this,
                        StatusCodes.Status403Forbidden,
                        "Forbidden",
                        "You can only transmit clinical files for patients registered under your clinic.");
                }
            }

            var command = CreateClinicalTransmissionCommandFromResourceAssembler.ToCommandFromResource(resource);
            var result = await clinicalTransmissionCommandService.Handle(command, cancellationToken);

            return CommunicationActionResultAssembler.ToActionResultFromClinicalTransmissionResult(
                this,
                result,
                errorLocalizer,
                problemDetailsFactory,
                createdTransmission => CreatedAtAction(nameof(GetTransmissionById),
                    new { id = createdTransmission.Id.Value },
                    ClinicalTransmissionResourceFromEntityAssembler.ToResourceFromEntity(createdTransmission))
            );
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation failed while creating clinical transmission for patient {PatientId}",
                resource.PatientId);
            return problemDetailsFactory.CreateProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                CommunicationError.InvalidCommunicationData,
                errorLocalizer[$"CommunicationError.{nameof(CommunicationError.InvalidCommunicationData)}"]
            );
        }
    }

    /// <summary>
    ///     Gets clinical data transmissions, optionally filtered by patient.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Technician)}")]
    [EndpointSummary("Get all workshop clinical transmissions")]
    [EndpointDescription("Retrieves clinical dossier transmissions shared between the authenticated clinic and allied orthoprosthetic workshops, optionally filtered by patientId. Authorized roles: ClinicalProfessional, Technician.")]
    [ProducesResponseType(typeof(IEnumerable<ClinicalTransmissionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetTransmissions([FromQuery] int? patientId = null,
        CancellationToken cancellationToken = default)
    {
        if (patientId is <= 0)
        {
            return problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "patientId must be greater than zero.");
        }

        var clinicOwnerId = currentUser.ClinicOwnerUserId;
        if (clinicOwnerId is null)
            return Ok(Array.Empty<ClinicalTransmissionResource>());

        try
        {
            var allowedPatientIds = await externalPatientService.FetchPatientIdsByClinicalProfessionalIdAsync(
                clinicOwnerId.Value,
                cancellationToken);

            if (patientId.HasValue && !allowedPatientIds.Contains(patientId.Value))
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access transmissions for patients registered under your clinic.");
            }

            var query = new GetAllClinicalTransmissionsQuery(
                patientId is null ? null : new PatientId(patientId.Value));
            var transmissions = await clinicalTransmissionQueryService.Handle(query, cancellationToken);
            var scopedTransmissions = transmissions.Where(t => allowedPatientIds.Contains(t.PatientId.Value));
            return Ok(scopedTransmissions.Select(ClinicalTransmissionResourceFromEntityAssembler.ToResourceFromEntity));
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation failed while querying clinical transmissions for patient {PatientId}",
                patientId);
            return problemDetailsFactory.CreateProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                CommunicationError.InvalidCommunicationData,
                errorLocalizer[$"CommunicationError.{nameof(CommunicationError.InvalidCommunicationData)}"]
            );
        }
    }

    /// <summary>
    ///     Gets a clinical data transmission by id.
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Technician)}")]
    [EndpointSummary("Get a workshop clinical transmission by ID")]
    [EndpointDescription("Retrieves a single workshop clinical transmission record by its unique identifier. Authorized roles: ClinicalProfessional, Technician.")]
    [ProducesResponseType(typeof(ClinicalTransmissionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTransmissionById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Transmission id must be greater than zero.");
        }

        var transmission =
            await clinicalTransmissionQueryService.Handle(new GetClinicalTransmissionByIdQuery(id), cancellationToken);
        if (transmission is not null)
        {
            var clinicOwnerId = currentUser.ClinicOwnerUserId;
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                transmission.PatientId.Value,
                cancellationToken);
            if (clinicOwnerId is null || ownerId != clinicOwnerId.Value)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access transmissions for patients registered under your clinic.");
            }
        }

        return CommunicationActionResultAssembler.ToActionResultFromGetClinicalTransmissionByIdResult(
            this,
            transmission,
            errorLocalizer,
            problemDetailsFactory,
            foundTransmission => Ok(ClinicalTransmissionResourceFromEntityAssembler.ToResourceFromEntity(foundTransmission))
        );
    }
}
