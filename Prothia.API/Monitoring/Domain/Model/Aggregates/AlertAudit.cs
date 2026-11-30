using Prothia.API.Shared.Domain.Model;
using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Monitoring.Domain.Model.Aggregates;

/// <summary>
/// Represents an audit record for an alert in the monitoring domain, containing timestamps for when the alert was created and last updated. This class implements the IAuditableEntity interface, allowing it to be used in auditing scenarios where tracking the creation and modification times of alerts is necessary.
/// </summary>
public partial class AlertAudit: IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}