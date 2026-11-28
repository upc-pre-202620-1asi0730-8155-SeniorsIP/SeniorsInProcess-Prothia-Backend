using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Communication.Application.CommandServices;
using Prothia.API.Communication.Application.Internal.OutboundServices.ACL;
using Prothia.API.Communication.Application.QueryServices;
using Prothia.API.Communication.Domain.Model;
using Prothia.API.Communication.Domain.Model.Aggregates;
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
///     Clinical messages' controller.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = $"{nameof(ERole.ClinicalProfessional)},{nameof(ERole.Patient)},{nameof(ERole.Technician)}")]
[Tags("Available Messages Endpoints.")]
public class MessagesController(
    IClinicalMessageCommandService clinicalMessageCommandService,
    IClinicalMessageQueryService clinicalMessageQueryService,
    ExternalPatientService externalPatientService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory,
    ILogger<MessagesController> logger)
    : ControllerBase
{
    /// <summary>
    ///     Creates a clinical message in the patient-clinic communication thread.
    /// </summary>
    [HttpPost]
    [EndpointSummary("Send a clinical consultation message")]
    [EndpointDescription("Sends a message in the clinical communication thread between a patient and their treating clinic. Automatically derives sender identity from the JWT token and scopes the message to patientId and clinicalProfessionalId. Authorized roles: ClinicalProfessional, Patient, Technician.")]
    [ProducesResponseType(typeof(ClinicalMessageResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateMessage([FromBody] CreateClinicalMessageResource resource,
        CancellationToken cancellationToken)
    {
        if (currentUser.Role is not (ERole.ClinicalProfessional or ERole.Technician or ERole.Patient))
        {
            return problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Authenticated user does not have a valid role to send messages.");
        }

        int? targetPatientId;
        int? targetClinicId;

        if (currentUser.IsPatient)
        {
            if (currentUser.PatientId is null)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "Patients without a linked patient record cannot send clinical messages.");
            }

            targetPatientId = currentUser.PatientId.Value;
            targetClinicId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                                 targetPatientId.Value,
                                 cancellationToken)
                             ?? currentUser.CreatedByUserId;
        }
        else
        {
            targetClinicId = currentUser.ClinicOwnerUserId;
            if (targetClinicId is null)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "Authenticated user is not associated with a clinic.");
            }

            if (resource.PatientId is null or <= 0)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status400BadRequest,
                    "Bad Request",
                    "PatientId is required when sending a message from the clinical or workshop portal.");
            }

            var patientExists = await externalPatientService.ExistsPatientByIdAsync(
                new PatientId(resource.PatientId.Value),
                cancellationToken);
            if (!patientExists)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status404NotFound,
                    "Not Found",
                    "The specified patient record was not found.");
            }

            var patientClinicId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                resource.PatientId.Value,
                cancellationToken);
            if (patientClinicId != targetClinicId.Value)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only message patients registered under your clinic.");
            }

            targetPatientId = resource.PatientId.Value;
        }

        var (derivedSender, derivedSenderRole) = currentUser.Role switch
        {
            ERole.ClinicalProfessional => (MessageSender.Therapist, "Fisioterapeuta"),
            ERole.Technician => (MessageSender.Technician, "Técnico Ortopédico"),
            ERole.Patient => (MessageSender.User, "Paciente"),
            _ => throw new InvalidOperationException("Unsupported role.")
        };

        var rawName = !string.IsNullOrWhiteSpace(currentUser.FullName)
            ? currentUser.FullName.Trim()
            : !string.IsNullOrWhiteSpace(currentUser.Username)
                ? currentUser.Username.Trim()
                : "User";
        var derivedSenderName = rawName.Length > ClinicalMessage.SenderNameMaxLength
            ? rawName[..ClinicalMessage.SenderNameMaxLength]
            : rawName;

        try
        {
            var command = CreateClinicalMessageCommandFromResourceAssembler.ToCommandFromResource(
                resource,
                derivedSender,
                derivedSenderName,
                derivedSenderRole,
                targetPatientId,
                targetClinicId);
            var result = await clinicalMessageCommandService.Handle(command, cancellationToken);

            return CommunicationActionResultAssembler.ToActionResultFromClinicalMessageResult(
                this,
                result,
                errorLocalizer,
                problemDetailsFactory,
                createdMessage => CreatedAtAction(nameof(GetMessageById), new { id = createdMessage.Id.Value },
                    ClinicalMessageResourceFromEntityAssembler.ToResourceFromEntity(createdMessage))
            );
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation failed while creating clinical message from {SenderName}",
                derivedSenderName);
            return problemDetailsFactory.CreateProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                CommunicationError.InvalidCommunicationData,
                errorLocalizer[$"CommunicationError.{nameof(CommunicationError.InvalidCommunicationData)}"]
            );
        }
    }

    /// <summary>
    ///     Gets clinical messages scoped to the authenticated patient or clinic.
    /// </summary>
    [HttpGet]
    [EndpointSummary("Get clinical consultation messages")]
    [EndpointDescription("Retrieves messages in the patient-clinic communication channel. Patients receive their own thread automatically; clinicians can filter by patientId to view a specific patient's conversation. Authorized roles: ClinicalProfessional, Patient, Technician.")]
    [ProducesResponseType(typeof(IEnumerable<ClinicalMessageResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMessages(
        [FromQuery] int? patientId = null,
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

        if (currentUser.IsPatient)
        {
            if (patientId.HasValue && (currentUser.PatientId is null || patientId.Value != currentUser.PatientId.Value))
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "Patients can only access their own messages.");
            }

            if (currentUser.PatientId is null)
                return Ok(Array.Empty<ClinicalMessageResource>());

            var patientMessages = await clinicalMessageQueryService.Handle(
                new GetAllClinicalMessagesQuery(PatientId: currentUser.PatientId.Value),
                cancellationToken);
            return Ok(patientMessages.Select(ClinicalMessageResourceFromEntityAssembler.ToResourceFromEntity));
        }

        var clinicOwnerId = currentUser.ClinicOwnerUserId;
        if (clinicOwnerId is null)
            return Ok(Array.Empty<ClinicalMessageResource>());

        if (patientId.HasValue)
        {
            var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                patientId.Value,
                cancellationToken);
            if (ownerId.HasValue && ownerId.Value != clinicOwnerId.Value)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access messages for patients registered under your clinic.");
            }
        }

        var messages = await clinicalMessageQueryService.Handle(
            new GetAllClinicalMessagesQuery(patientId, clinicOwnerId.Value),
            cancellationToken);
        return Ok(messages.Select(ClinicalMessageResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>
    ///     Gets a clinical message by id.
    /// </summary>
    [HttpGet("{id:int}")]
    [EndpointSummary("Get a clinical message by ID")]
    [EndpointDescription("Retrieves a single clinical message by its unique identifier, enforcing patient and clinic ownership. Authorized roles: ClinicalProfessional, Patient, Technician.")]
    [ProducesResponseType(typeof(ClinicalMessageResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMessageById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Message id must be greater than zero.");
        }

        var message = await clinicalMessageQueryService.Handle(new GetClinicalMessageByIdQuery(id), cancellationToken);
        if (message is not null)
        {
            if (currentUser.IsPatient)
            {
                if (currentUser.PatientId is null || message.PatientId != currentUser.PatientId.Value)
                {
                    return problemDetailsFactory.CreateStatusProblemDetails(
                        this,
                        StatusCodes.Status403Forbidden,
                        "Forbidden",
                        "Patients can only access their own messages.");
                }
            }
            else if (currentUser.ClinicOwnerUserId is null || message.ClinicalProfessionalId != currentUser.ClinicOwnerUserId.Value)
            {
                return problemDetailsFactory.CreateStatusProblemDetails(
                    this,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You can only access messages belonging to your clinic.");
            }
        }

        return CommunicationActionResultAssembler.ToActionResultFromGetClinicalMessageByIdResult(
            this,
            message,
            errorLocalizer,
            problemDetailsFactory,
            foundMessage => Ok(ClinicalMessageResourceFromEntityAssembler.ToResourceFromEntity(foundMessage))
        );
    }
}
