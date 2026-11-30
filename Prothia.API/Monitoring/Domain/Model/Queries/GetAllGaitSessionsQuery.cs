using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Queries;

/// <summary>
/// Represents a query to retrieve all gait sessions, optionally filtered by patient ID in the monitoring domain.
/// </summary>
/// <param name="PatientId"></param>
public record GetAllGaitSessionsQuery(PatientId? PatientId = null);
