using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Monitoring.Domain.Model.Events;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Model.Aggregates.Internal;

namespace Prothia.API.Monitoring.Domain.Model.Aggregates;

/// <summary>
/// Represents an alert in the monitoring domain, encapsulating information about the patient, deviation type, recorded value, threshold, severity, status, and timestamps for when the alert occurred and was resolved. This aggregate root is responsible for managing the lifecycle of alerts and raising domain events when significant actions occur, such as the creation or resolution of an alert.
/// </summary>
public partial class Alert : AggregateRoot
{
    public const int PatientNameMaxLength = 150;

    public AlertId Id { get; private set; }
    public PatientId PatientId { get; private set; }
    public string PatientName { get; private set; }
    public DeviationType DeviationType { get; private set; }
    public ReadingText RecordedValue { get; private set; }
    public ReadingText Threshold { get; private set; }
    public EAlertSeverity Severity { get; private set; }
    public EAlertStatus Status { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    
    public bool IsPending => Status == EAlertStatus.Pending;

    protected Alert()
    {
        PatientName = string.Empty;
        DeviationType = null!;
        RecordedValue = null!;
        Threshold = null!;
    }

    public Alert(CreateAlertCommand command, string patientName)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (string.IsNullOrWhiteSpace(patientName))
            throw new ArgumentException("PatientName cannot be null or whitespace.", nameof(patientName));
        if (patientName.Trim().Length > PatientNameMaxLength)
            throw new ArgumentException($"PatientName cannot exceed {PatientNameMaxLength} characters.",
                nameof(patientName));
        if (!Enum.IsDefined(command.Severity))
            throw new ArgumentOutOfRangeException(nameof(command), command.Severity, "Invalid alert severity.");

        PatientId = command.PatientId;
        PatientName = patientName.Trim();
        DeviationType = command.DeviationType;
        RecordedValue = command.RecordedValue;
        Threshold = command.Threshold;
        Severity = command.Severity;
        Status = EAlertStatus.Pending;
        OccurredAt = command.OccurredAt;

        AddDomainEvent(new AlertCreatedEvent(PatientId.Value, DeviationType.Value, Severity));
    }
    
    public void Resolve(DateTimeOffset resolvedAt)
    {
        if (!IsPending) throw new InvalidOperationException("The alert is already resolved.");
        Status = EAlertStatus.Resolved;
        ResolvedAt = resolvedAt;
    }
}
