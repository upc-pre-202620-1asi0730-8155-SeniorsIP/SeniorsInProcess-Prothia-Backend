using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Billing.Application.CommandServices;
using Prothia.API.Billing.Application.QueryServices;
using Prothia.API.Billing.Domain.Model.Queries;
using Prothia.API.Billing.Interfaces.Rest.Resources;
using Prothia.API.Billing.Interfaces.Rest.Transform;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Interfaces.Rest.ProblemDetails;
using Prothia.API.Shared.Resources.Errors;

namespace Prothia.API.Billing.Interfaces.Rest;

/// <summary>
/// Controller for managing clinic subscriptions in the billing domain. Provides endpoints for creating, retrieving, and updating clinic subscriptions for authenticated ClinicalProfessional users.
/// </summary>
/// <param name="clinicSubscriptionCommandService"></param>
/// <param name="clinicSubscriptionQueryService"></param>
/// <param name="currentUser"></param>
/// <param name="errorLocalizer"></param>
/// <param name="problemDetailsFactory"></param>

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = nameof(ERole.ClinicalProfessional))]
[Tags("Available Clinic Subscriptions Endpoints.")]
public class ClinicSubscriptionsController(
    IClinicSubscriptionCommandService clinicSubscriptionCommandService,
    IClinicSubscriptionQueryService clinicSubscriptionQueryService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpPost]
    [EndpointSummary("Create an institutional clinic subscription")]
    [EndpointDescription("Creates an institutional SaaS subscription plan (plan tier, annual fee, patient monitoring quota, renewal dates, and corporate payment method) for the authenticated ClinicalProfessional. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ClinicSubscriptionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateClinicSubscription([FromBody] CreateClinicSubscriptionResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateClinicSubscriptionCommandFromResourceAssembler.ToCommandFromResource(resource) with
        {
            ClinicalProfessionalId = currentUser.UserId
        };
        var result = await clinicSubscriptionCommandService.Handle(command, cancellationToken);

        return BillingActionResultAssembler.ToActionResultFromClinicSubscriptionResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdSubscription => CreatedAtAction(nameof(GetClinicSubscriptionById),
                new { id = createdSubscription.Id.Value },
                ClinicSubscriptionResourceFromEntityAssembler.ToResourceFromEntity(createdSubscription))
        );
    }

    [HttpGet]
    [EndpointSummary("Get clinic subscriptions")]
    [EndpointDescription("Retrieves the active institutional SaaS subscription and patient quota usage for the authenticated ClinicalProfessional's clinic. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(IEnumerable<ClinicSubscriptionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetClinicSubscriptions(CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return Ok(Array.Empty<ClinicSubscriptionResource>());

        var subscriptions = await clinicSubscriptionQueryService.Handle(new GetAllClinicSubscriptionsQuery(),
            cancellationToken);
        var scoped = subscriptions.Where(s => s.ClinicalProfessionalId == currentUser.UserId.Value);
        return Ok(scoped.Select(ClinicSubscriptionResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a clinic subscription by ID")]
    [EndpointDescription("Retrieves a specific institutional clinic subscription by its unique identifier, enforcing clinic ownership. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ClinicSubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClinicSubscriptionById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Clinic subscription id must be greater than zero.");
        }

        var subscription = await clinicSubscriptionQueryService.Handle(new GetClinicSubscriptionByIdQuery(id),
            cancellationToken);

        if (subscription is not null &&
            (currentUser.UserId is null || subscription.ClinicalProfessionalId != currentUser.UserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only access subscriptions belonging to your clinic.");
        }

        return BillingActionResultAssembler.ToActionResultFromGetClinicSubscriptionByIdResult(
            this,
            subscription,
            _errorLocalizer,
            _problemDetailsFactory,
            foundSubscription => Ok(ClinicSubscriptionResourceFromEntityAssembler.ToResourceFromEntity(foundSubscription))
        );
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Update an institutional clinic subscription")]
    [EndpointDescription("Updates the plan quota, renewal status, or corporate payment card details of an existing institutional clinic subscription. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ClinicSubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateClinicSubscription(int id,
        [FromBody] UpdateClinicSubscriptionResource resource, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Clinic subscription id must be greater than zero.");
        }

        var existing = await clinicSubscriptionQueryService.Handle(new GetClinicSubscriptionByIdQuery(id),
            cancellationToken);
        if (existing is not null &&
            (currentUser.UserId is null || existing.ClinicalProfessionalId != currentUser.UserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only update subscriptions belonging to your clinic.");
        }

        var command = UpdateClinicSubscriptionCommandFromResourceAssembler.ToCommandFromResource(id, resource);
        var result = await clinicSubscriptionCommandService.Handle(command, cancellationToken);

        return BillingActionResultAssembler.ToActionResultFromClinicSubscriptionResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            updatedSubscription => Ok(ClinicSubscriptionResourceFromEntityAssembler.ToResourceFromEntity(updatedSubscription))
        );
    }
}
