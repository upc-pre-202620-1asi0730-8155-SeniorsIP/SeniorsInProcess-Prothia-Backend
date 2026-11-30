namespace Prothia.API.Monitoring.Interfaces.Rest.Resources;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="PatientId"></param>
/// <param name="RecordedAt"></param>
/// <param name="DurationMinutes"></param>
/// <param name="Steps"></param>
/// <param name="Cadence"></param>
/// <param name="SymmetryPercent"></param>
/// <param name="SymmetryGrade"></param>
/// <param name="AlertsCount"></param>
/// <param name="ImpactPeakNewtons"></param>
public record GaitSessionResource(
    int Id,
    int PatientId,
    DateTimeOffset RecordedAt,
    int DurationMinutes,
    int Steps,
    int Cadence,
    int SymmetryPercent,
    string SymmetryGrade,
    int AlertsCount,
    int ImpactPeakNewtons);