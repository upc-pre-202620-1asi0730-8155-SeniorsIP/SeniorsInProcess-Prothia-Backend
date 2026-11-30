namespace Prothia.API.Billing.Domain.Model.ValueObjects;

/// <summary>
/// Represents the status of an invoice in the billing system.
/// </summary>

public enum InvoiceStatus
{
    Paid,
    Pending,
    Cancelled,
}