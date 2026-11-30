namespace Prothia.API.Workshop.Domain.Model.ValueObjects;

/// <summary>
/// Specifies the operational and storage statuses for a prosthesis.
/// </summary>

public enum ProsthesisStatus
{
    Optimal,
    Warning,
    Critical,
    Storage
}