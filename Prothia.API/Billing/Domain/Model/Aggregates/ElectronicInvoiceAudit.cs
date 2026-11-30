using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Billing.Domain.Model.Aggregates;

/// <summary>
/// Represents an auditable entity for electronic invoices, including properties for tracking creation and update timestamps.
/// </summary>

public partial class ElectronicInvoice : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}