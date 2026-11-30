using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Queries;

/// <summary>
/// Represents a query to retrieve all alerts, optionally filtered by patient ID and/or alert status in the monitoring domain.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="Status"></param>
public record GetAllAlertsQuery(PatientId? PatientId = null, EAlertStatus? Status = null);