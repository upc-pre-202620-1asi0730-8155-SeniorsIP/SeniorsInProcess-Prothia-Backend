using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Queries;

/// <summary>
/// Represents a query to retrieve a threshold profile by its unique identifier in the monitoring domain.
/// </summary>
/// <param name="Id"></param>
public record GetThresholdProfileByIdQuery(ThresholdProfileId Id)
{
    public GetThresholdProfileByIdQuery(int id) : this(new ThresholdProfileId(id))
    {
    }
}
