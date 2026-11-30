using Prothia.API.Shared.Domain.Model.Aggregates.Internal;
using Prothia.API.Workshop.Domain.Model.Commands;
using Prothia.API.Workshop.Domain.Model.ValueObjects;

namespace Prothia.API.Workshop.Domain.Model.Aggregates;

/// <summary>
/// Represents a prosthesis in the workshop domain, including details such as serial number, type, patient name, clinic name, accumulated cycles, cycle limit, last service date, status, battery level, sensor status, K-level, socket type, knee type, foot type, and associated clinical professional ID. This class is an aggregate root in the domain model and encapsulates the business logic related to prostheses.
/// </summary>

public partial class Prosthesis : AggregateRoot
{
    public const int TypeMaxLength = 100;
    public const int PatientNameMaxLength = 150;
    public const int ClinicNameMaxLength = 150;
    public const int LastServiceMaxLength = 50;
    public const int ComponentTypeMaxLength = 100;
    public const int BatteryLevelMin = 0;
    public const int BatteryLevelMax = 100;

    public ProsthesisId Id { get; private set; }
    public SerialNumber SerialNumber { get; private set; }
    public string Type { get; private set; }
    public string PatientName { get; private set; }
    public string ClinicName { get; private set; }
    public int AccumulatedCycles { get; private set; }
    public int CycleLimit { get; private set; }
    public string LastService { get; private set; }
    public ProsthesisStatus Status { get; private set; }
    public int BatteryLevel { get; private set; }
    public SensorStatus SensorStatus { get; private set; }
    public WorkshopKLevel KLevel { get; private set; }
    public string SocketType { get; private set; }
    public string KneeType { get; private set; }
    public string FootType { get; private set; }
    public int? ClinicalProfessionalId { get; private set; }

    protected Prosthesis()
    {
        SerialNumber = null!;
        Type = string.Empty;
        PatientName = string.Empty;
        ClinicName = string.Empty;
        LastService = string.Empty;
        SocketType = string.Empty;
        KneeType = string.Empty;
        FootType = string.Empty;
    }

    public Prosthesis(CreateProsthesisCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(command.SerialNumber);
        if (string.IsNullOrWhiteSpace(command.Type))
            throw new ArgumentException("Type cannot be null or whitespace.", nameof(command));
        if (command.AccumulatedCycles < 0)
            throw new ArgumentOutOfRangeException(nameof(command), command.AccumulatedCycles,
                "AccumulatedCycles cannot be negative.");
        if (command.CycleLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(command), command.CycleLimit,
                "CycleLimit must be greater than zero.");
        if (command.BatteryLevel is < BatteryLevelMin or > BatteryLevelMax)
            throw new ArgumentOutOfRangeException(nameof(command), command.BatteryLevel,
                $"BatteryLevel must be between {BatteryLevelMin} and {BatteryLevelMax}.");
        if (!Enum.IsDefined(command.Status))
            throw new ArgumentOutOfRangeException(nameof(command), command.Status, "Invalid prosthesis status.");
        if (!Enum.IsDefined(command.SensorStatus))
            throw new ArgumentOutOfRangeException(nameof(command), command.SensorStatus, "Invalid sensor status.");
        if (!Enum.IsDefined(command.KLevel))
            throw new ArgumentOutOfRangeException(nameof(command), command.KLevel, "Invalid K-level.");

        SerialNumber = command.SerialNumber;
        Type = command.Type.Trim();
        PatientName = (command.PatientName ?? string.Empty).Trim();
        ClinicName = (command.ClinicName ?? string.Empty).Trim();
        AccumulatedCycles = command.AccumulatedCycles;
        CycleLimit = command.CycleLimit;
        LastService = (command.LastService ?? string.Empty).Trim();
        Status = command.Status;
        BatteryLevel = command.BatteryLevel;
        SensorStatus = command.SensorStatus;
        KLevel = command.KLevel;
        SocketType = (command.SocketType ?? string.Empty).Trim();
        KneeType = (command.KneeType ?? string.Empty).Trim();
        FootType = (command.FootType ?? string.Empty).Trim();
        ClinicalProfessionalId = command.ClinicalProfessionalId;
    }

    public void Associate(string? patientName, string? clinicName)
    {
        PatientName = (patientName ?? string.Empty).Trim();
        ClinicName = (clinicName ?? string.Empty).Trim();
        Status = ProsthesisStatus.Optimal;
        SensorStatus = SensorStatus.Online;
    }
}
