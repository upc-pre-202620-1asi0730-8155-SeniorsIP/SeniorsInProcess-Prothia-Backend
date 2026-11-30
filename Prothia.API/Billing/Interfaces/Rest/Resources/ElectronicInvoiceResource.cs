namespace Prothia.API.Billing.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource for an electronic invoice in the billing domain.
/// </summary>
/// <param name="Id"></param>
/// <param name="InvoiceNumber"></param>
/// <param name="IssueDate"></param>
/// <param name="Concept"></param>
/// <param name="Amount"></param>
/// <param name="Currency"></param>
/// <param name="Status"></param>
/// <param name="StatusLabel"></param>
/// <param name="DownloadUrl"></param>

public record ElectronicInvoiceResource(
    int Id,
    string InvoiceNumber,
    string IssueDate,
    string Concept,
    decimal Amount,
    string Currency,
    string Status,
    string StatusLabel,
    string DownloadUrl);