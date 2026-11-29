using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Prescriptions.Domain.Model.Aggregates;

/// <summary>
///     Audit metadata partial for <see cref="Exercise" />, automatically populated by <c>AuditableEntityInterceptor</c>.
/// </summary>
public partial class Exercise : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}