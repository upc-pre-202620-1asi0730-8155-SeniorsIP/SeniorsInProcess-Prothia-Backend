namespace Prothia.API.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Supported IAM roles in Prothia. Strictly limited to three roles (no separate Admin role).
/// </summary>
public enum ERole
{
    ClinicalProfessional,
    Patient,
    Technician
}
