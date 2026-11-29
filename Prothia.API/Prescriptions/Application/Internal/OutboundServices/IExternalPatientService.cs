using Prothia.API.Prescriptions.Domain.Model.ValueObjects;

namespace Prothia.API.Prescriptions.Application.Internal.OutboundServices;

/// <summary>
///     Outbound port through which Prescriptions asks the Patients bounded context about patients.
/// </summary>
public interface IExternalPatientService
{
    /// <summary>Returns whether a patient with the specified identifier exists in the Patients context.</summary>
    Task<bool> ExistsPatientByIdAsync(PatientId patientId, CancellationToken cancellationToken = default);
}