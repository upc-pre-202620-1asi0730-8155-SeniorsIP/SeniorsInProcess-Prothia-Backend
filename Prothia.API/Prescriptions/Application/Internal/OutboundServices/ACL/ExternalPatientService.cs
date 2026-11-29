using Prothia.API.Patients.Interfaces.ACL;
using Prothia.API.Prescriptions.Domain.Model.ValueObjects;

namespace Prothia.API.Prescriptions.Application.Internal.OutboundServices.ACL;

/// <summary>
///     Anti-corruption layer adapter: translates Prescriptions' needs into calls to the Patients context facade.
/// </summary>
public class ExternalPatientService(IPatientsContextFacade patientsContextFacade)
{
    /// <summary>Checks whether the given patient exists in the Patients context.</summary>
    public Task<bool> ExistsPatientByIdAsync(PatientId patientId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.ExistsPatientByIdAsync(patientId.Value, cancellationToken);

    /// <summary>Fetches the clinical professional ID assigned to a patient, used for ownership authorization.</summary>
    public Task<int?> FetchClinicalProfessionalIdByPatientIdAsync(int patientId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.FetchClinicalProfessionalIdByPatientIdAsync(patientId, cancellationToken);

    /// <summary>Fetches the set of patient IDs managed by a clinical professional to scope list queries.</summary>
    public Task<IReadOnlySet<int>> FetchPatientIdsByClinicalProfessionalIdAsync(int clinicalProfessionalId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.FetchPatientIdsByClinicalProfessionalIdAsync(clinicalProfessionalId, cancellationToken);
}