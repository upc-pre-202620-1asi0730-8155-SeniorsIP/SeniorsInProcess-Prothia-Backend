using Prothia.API.Billing.Domain.Model.Aggregates;
using Prothia.API.Billing.Domain.Model.Queries;

namespace Prothia.API.Billing.Application.QueryServices;

/// <summary>
/// Represents a service that handles queries related to electronic invoices.
/// </summary>

public interface IElectronicInvoiceQueryService
{
    Task<IEnumerable<ElectronicInvoice>> Handle(GetAllElectronicInvoicesQuery query,
        CancellationToken cancellationToken = default);

    Task<ElectronicInvoice?> Handle(GetElectronicInvoiceByIdQuery query, CancellationToken cancellationToken = default);
}