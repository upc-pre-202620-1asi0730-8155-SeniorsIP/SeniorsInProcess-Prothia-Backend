using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Prescriptions.Domain.Model.Entities;

/// <summary>
///     Audit metadata partial for <see cref="PrescribedExercise" />, automatically populated by <c>AuditableEntityInterceptor</c>.
/// </summary>
public partial class PrescribedExercise : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}