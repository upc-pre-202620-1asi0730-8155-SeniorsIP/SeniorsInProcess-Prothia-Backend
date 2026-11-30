namespace Prothia.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents the symmetry grade of a patient in the monitoring domain, with possible values of NeedsAttention, Acceptable, Optimal, and Excellent.
/// </summary>
public enum ESymmetryGrade
{
    NeedsAttention,
    Acceptable,
    Optimal,
    Excellent
}