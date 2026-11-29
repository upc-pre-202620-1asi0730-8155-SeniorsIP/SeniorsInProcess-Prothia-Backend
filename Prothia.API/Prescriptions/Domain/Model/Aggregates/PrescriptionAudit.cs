using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Prescriptions.Domain.Model.Aggregates;

/// <summary>
///     Audit metadata partial for <see cref="Prescription" />, automatically populated by <c>AuditableEntityInterceptor</c>.
/// </summary>
public partial class Prescription : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}