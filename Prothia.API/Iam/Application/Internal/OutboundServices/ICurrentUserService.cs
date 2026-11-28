using Prothia.API.Iam.Domain.Model.ValueObjects;

namespace Prothia.API.Iam.Application.Internal.OutboundServices;

public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    int? UserId { get; }
    string? Username { get; }
    string? FullName { get; }
    ERole? Role { get; }
    int? PatientId { get; }
    int? CreatedByUserId { get; }
    int? ClinicOwnerUserId { get; }
    bool IsClinicalProfessional { get; }
    bool IsPatient { get; }
    bool IsTechnician { get; }
}
