namespace Prothia.API.Patients.Interfaces.ACL;

/// <summary>
///  Defines a facade interface for accessing patient-related data and operations, providing methods to check the existence of patients, fetch patient details, and retrieve patient IDs based on clinical professional associations. This interface abstracts the underlying data access mechanisms, allowing for a simplified and consistent way to interact with patient information within the application.
/// </summary>
public interface IPatientsContextFacade
{
    Task<bool> ExistsPatientByIdAsync(int patientId, CancellationToken cancellationToken = default);
    
    Task<string?> FetchPatientFullNameByIdAsync(int patientId, CancellationToken cancellationToken = default);

    Task<int?> FetchClinicalProfessionalIdByPatientIdAsync(int patientId, CancellationToken cancellationToken = default);

    Task<IReadOnlySet<int>> FetchPatientIdsByClinicalProfessionalIdAsync(int clinicalProfessionalId,
        CancellationToken cancellationToken = default);
}