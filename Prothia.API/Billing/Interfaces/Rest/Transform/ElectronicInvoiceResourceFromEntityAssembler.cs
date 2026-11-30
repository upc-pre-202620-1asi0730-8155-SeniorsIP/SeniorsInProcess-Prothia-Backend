using Prothia.API.Billing.Domain.Model.Aggregates;
using Prothia.API.Billing.Interfaces.Rest.Resources;
using Prothia.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

namespace Prothia.API.Billing.Interfaces.Rest.Transform;

/// <summary>
/// Provides methods to transform ElectronicInvoice domain entities into ElectronicInvoiceResource for REST API responses.
/// </summary>

public static class ElectronicInvoiceResourceFromEntityAssembler
{
    public static ElectronicInvoiceResource ToResourceFromEntity(ElectronicInvoice entity) =>
        new(
            entity.Id.Value,
            entity.InvoiceNumber.Value,
            entity.IssueDate,
            entity.Concept,
            entity.Amount,
            entity.Currency,
            entity.Status.ToCamelCaseString(),
            entity.StatusLabel,
            entity.DownloadUrl);
}