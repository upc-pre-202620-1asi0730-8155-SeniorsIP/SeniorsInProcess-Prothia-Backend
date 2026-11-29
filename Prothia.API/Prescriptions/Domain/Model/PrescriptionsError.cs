namespace Prothia.API.Prescriptions.Domain.Model;

/// <summary>
///     Error codes used within the Prescriptions bounded context for localized Problem Details responses.
/// </summary>
public enum PrescriptionsError
{
    None,
    PatientNotFound,
    ExerciseNotFound,
    DuplicateExerciseName,
    PrescriptionNotFound,
    InvalidPrescriptionData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}