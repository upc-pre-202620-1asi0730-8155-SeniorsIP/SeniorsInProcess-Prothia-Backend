using Prothia.API.Billing.Domain.Model.ValueObjects;

namespace Prothia.API.Billing.Domain.Model.Commands;

/// <summary>
/// Represents a command to create an electronic invoice, including properties for invoice number, issue date, concept, amount, currency, status, status label, download URL, and an optional clinical professional ID.
/// </summary>
/// <param name="InvoiceNumber"></param>
/// <param name="IssueDate"></param>
/// <param name="Concept"></param>
/// <param name="Amount"></param>
/// <param name="Currency"></param>
/// <param name="Status"></param>
/// <param name="StatusLabel"></param>
/// <param name="DownloadUrl"></param>
/// <param name="ClinicalProfessionalId"></param>

public record CreateElectronicInvoiceCommand(
    InvoiceNumber InvoiceNumber,
    string IssueDate,
    string Concept,
    decimal Amount,
    string Currency,
    InvoiceStatus Status,
    string StatusLabel,
    string DownloadUrl,
    int? ClinicalProfessionalId = null);