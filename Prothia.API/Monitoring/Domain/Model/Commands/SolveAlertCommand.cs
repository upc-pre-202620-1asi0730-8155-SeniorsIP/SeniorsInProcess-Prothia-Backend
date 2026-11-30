namespace Prothia.API.Monitoring.Domain.Model.Commands;

/// <summary>
/// Represents a command to solve an existing alert in the monitoring domain, identified by its unique AlertId.
/// </summary>
/// <param name="AlertId"></param>
public record SolveAlertCommand(int AlertId);