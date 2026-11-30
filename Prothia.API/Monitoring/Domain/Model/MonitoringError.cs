namespace Prothia.API.Monitoring.Domain.Model;

/// <summary>
/// Represents various error states that can occur when managing monitoring data.
/// </summary>
public enum MonitoringError
{
    None,
    PatientNotFound,
    AlertNotFound,
    AlertAlreadyResolved,
    ThresholdProfileNotFound,
    DuplicateThresholdProfileForPatient,
    GaitSessionNotFound,
    InvalidMonitoringData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}