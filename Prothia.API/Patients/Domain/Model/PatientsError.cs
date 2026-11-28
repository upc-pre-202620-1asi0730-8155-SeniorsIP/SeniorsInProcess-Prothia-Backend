namespace Prothia.API.Patients.Domain.Model;

/// <summary>
///  Represents various error states that can occur when managing patient data.
/// </summary>
public enum PatientsError
{
    None,
    PatientNotFound,
    DniAlreadyRegistered,
    InvalidPatientData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}