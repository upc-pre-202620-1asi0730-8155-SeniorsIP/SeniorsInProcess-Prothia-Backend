using Prothia.API.Shared.Domain.Model;
using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Monitoring.Domain.Model.Aggregates;

/// <summary>
/// Represents an audit record for a gait session in the monitoring domain, containing timestamps for when the gait session was created and last updated. This class implements the IAuditableEntity interface, allowing it to be used in auditing scenarios where tracking the creation and modification times of gait sessions is necessary.
/// </summary>
public partial class GaitSession : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
