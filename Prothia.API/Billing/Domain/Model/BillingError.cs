namespace Prothia.API.Billing.Domain.Model;

/// <summary>
/// Represents the different types of errors that can occur in the billing domain.
/// </summary>

public enum BillingError
{
    None,
    ClinicSubscriptionNotFound,
    ElectronicInvoiceNotFound,
    DuplicateInvoiceNumber,
    InvalidBillingData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}