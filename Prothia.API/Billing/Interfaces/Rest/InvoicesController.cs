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
/// Controller for managing electronic invoices in the billing domain. Provides endpoints for creating, retrieving, and listing electronic invoices for authenticated ClinicalProfessional users.
/// </summary>
/// <param name="electronicInvoiceCommandService"></param>
/// <param name="electronicInvoiceQueryService"></param>
/// <param name="currentUser"></param>
/// <param name="errorLocalizer"></param>
/// <param name="problemDetailsFactory"></param>

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = nameof(ERole.ClinicalProfessional))]
[Tags("Available Electronic Invoices Endpoints.")]
public class InvoicesController(
    IElectronicInvoiceCommandService electronicInvoiceCommandService,
    IElectronicInvoiceQueryService electronicInvoiceQueryService,
    ICurrentUserService currentUser,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpPost]
    [EndpointSummary("Create an electronic invoice")]
    [EndpointDescription("Issues a new electronic billing invoice for the authenticated ClinicalProfessional's clinic subscription or quota upgrade. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ElectronicInvoiceResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateInvoice([FromBody] CreateElectronicInvoiceResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateElectronicInvoiceCommandFromResourceAssembler.ToCommandFromResource(resource) with
        {
            ClinicalProfessionalId = currentUser.UserId
        };
        var result = await electronicInvoiceCommandService.Handle(command, cancellationToken);

        return BillingActionResultAssembler.ToActionResultFromElectronicInvoiceResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdInvoice => CreatedAtAction(nameof(GetInvoiceById), new { id = createdInvoice.Id.Value },
                ElectronicInvoiceResourceFromEntityAssembler.ToResourceFromEntity(createdInvoice))
        );
    }

    [HttpGet]
    [EndpointSummary("Get all electronic invoices")]
    [EndpointDescription("Retrieves the billing history of electronic invoices issued to the authenticated ClinicalProfessional's clinic. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(IEnumerable<ElectronicInvoiceResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetInvoices(CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is null)
            return Ok(Array.Empty<ElectronicInvoiceResource>());

        var invoices = await electronicInvoiceQueryService.Handle(new GetAllElectronicInvoicesQuery(),
            cancellationToken);
        var scoped = invoices.Where(i => i.ClinicalProfessionalId == currentUser.UserId.Value);
        return Ok(scoped.Select(ElectronicInvoiceResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get an electronic invoice by ID")]
    [EndpointDescription("Retrieves a single electronic invoice record by its unique identifier, enforcing clinic ownership. Authorized role: ClinicalProfessional.")]
    [ProducesResponseType(typeof(ElectronicInvoiceResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvoiceById(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "Invoice id must be greater than zero.");
        }

        var invoice = await electronicInvoiceQueryService.Handle(new GetElectronicInvoiceByIdQuery(id),
            cancellationToken);

        if (invoice is not null &&
            (currentUser.UserId is null || invoice.ClinicalProfessionalId != currentUser.UserId.Value))
        {
            return _problemDetailsFactory.CreateStatusProblemDetails(
                this,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You can only access invoices belonging to your clinic.");
        }

        return BillingActionResultAssembler.ToActionResultFromGetElectronicInvoiceByIdResult(
            this,
            invoice,
            _errorLocalizer,
            _problemDetailsFactory,
            foundInvoice => Ok(ElectronicInvoiceResourceFromEntityAssembler.ToResourceFromEntity(foundInvoice))
        );
    }
}
