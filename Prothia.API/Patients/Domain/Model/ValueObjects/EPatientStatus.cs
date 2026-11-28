namespace Prothia.API.Patients.Domain.Model.ValueObjects;

/// <summary>
///   Represents the status of a patient in terms of their health condition.
/// </summary>
public enum EPatientStatus
{
    Stable,
    Alert,
    Critical
}