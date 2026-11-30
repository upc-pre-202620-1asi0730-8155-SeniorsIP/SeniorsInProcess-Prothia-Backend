using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Commands;

/// <summary>
/// Represents a command to record a gait session for a patient in the monitoring domain, containing information about the patient, the time of recording, and various gait parameters such as duration, steps, cadence, symmetry, alerts count, and impact peak.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="RecordedAt"></param>
/// <param name="DurationMinutes"></param>
/// <param name="Steps"></param>
/// <param name="Cadence"></param>
/// <param name="SymmetryPercent"></param>
/// <param name="AlertsCount"></param>
/// <param name="ImpactPeakNewtons"></param>
public record RecordGaitSessionCommand(
    PatientId PatientId,
    DateTimeOffset RecordedAt,
    int DurationMinutes,
    int Steps,
    int Cadence,
    int SymmetryPercent,
    int AlertsCount,
    int ImpactPeakNewtons
    );