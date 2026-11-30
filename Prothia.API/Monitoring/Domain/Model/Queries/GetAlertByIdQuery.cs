using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Queries;

/// <summary>
/// Represents a query to retrieve an alert by its unique identifier in the monitoring domain.
/// </summary>
/// <param name="Id"></param>
public record GetAlertByIdQuery(AlertId Id)
{
    public GetAlertByIdQuery(int id) : this(new AlertId(id))
    {
    }
}