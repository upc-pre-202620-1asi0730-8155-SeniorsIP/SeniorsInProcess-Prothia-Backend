using System.ComponentModel.DataAnnotations;

namespace Prothia.API.Billing.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource for creating an electronic invoice in the billing domain.
/// </summary>
/// <param name="InvoiceNumber"></param>
/// <param name="IssueDate"></param>
/// <param name="Concept"></param>
/// <param name="Amount"></param>
/// <param name="Currency"></param>
/// <param name="Status"></param>
/// <param name="StatusLabel"></param>
/// <param name="DownloadUrl"></param>

public record CreateElectronicInvoiceResource(
    [Required(ErrorMessage = "RequiredInvoiceNumber")]
    string InvoiceNumber,
    [Required(ErrorMessage = "RequiredInvoiceIssueDate")]
    string IssueDate,
    [Required(ErrorMessage = "RequiredInvoiceConcept")]
    string Concept,
    [Range(0, double.MaxValue, ErrorMessage = "InvalidInvoiceAmount")]
    decimal Amount,
    [Required(ErrorMessage = "RequiredInvoiceCurrency")]
    string Currency,
    [Required(ErrorMessage = "RequiredInvoiceStatus")]
    string Status,
    [Required(ErrorMessage = "RequiredInvoiceStatusLabel")]
    string StatusLabel,
    [Required(ErrorMessage = "RequiredInvoiceDownloadUrl")]
    string DownloadUrl);