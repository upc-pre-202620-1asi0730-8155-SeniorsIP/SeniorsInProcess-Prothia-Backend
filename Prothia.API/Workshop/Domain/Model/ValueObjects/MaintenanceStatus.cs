namespace Prothia.API.Workshop.Domain.Model.ValueObjects;

/// <summary>
/// Represents the status of a maintenance schedule in the workshop domain. This enumeration defines the possible states of a maintenance schedule, including Scheduled, InProgress, and Completed. It is used to track and manage the progress of maintenance activities for prostheses within the application.
/// </summary>

public enum MaintenanceStatus
{
    Scheduled,
    InProgress,
    Completed
}