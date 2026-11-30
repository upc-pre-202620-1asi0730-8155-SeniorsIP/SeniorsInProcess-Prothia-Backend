using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Queries;

/// <summary>
/// Represents a query to retrieve a gait session by its unique identifier in the monitoring domain.
/// </summary>
/// <param name="Id"></param>
public record GetGaitSessionByIdQuery(GaitSessionId Id)
{
    public GetGaitSessionByIdQuery(int id) : this(new GaitSessionId(id))
    {
    }
}