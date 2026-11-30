using Prothia.API.Billing.Domain.Model.Aggregates;
using Prothia.API.Billing.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;

namespace Prothia.API.Billing.Application.CommandServices;

/// <summary>
/// Represents a service that handles commands related to electronic invoices.
/// </summary>

public interface IElectronicInvoiceCommandService
{
    Task<Result<ElectronicInvoice>> Handle(CreateElectronicInvoiceCommand command,
        CancellationToken cancellationToken = default);
}