using Prothia.API.Billing.Domain.Model.Aggregates;
using Prothia.API.Billing.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Billing.Domain.Repositories;

/// <summary>
/// Represents a repository for managing electronic invoices in the billing domain.
/// </summary>

public interface IElectronicInvoiceRepository : IBaseRepository<ElectronicInvoice>
{
    Task<ElectronicInvoice?> FindByInvoiceNumberAsync(InvoiceNumber invoiceNumber,
        CancellationToken cancellationToken = default);
}