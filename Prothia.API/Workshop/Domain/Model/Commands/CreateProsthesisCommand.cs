using Prothia.API.Workshop.Domain.Model.ValueObjects;

namespace Prothia.API.Workshop.Domain.Model.Commands;

/// <summary>
/// Represents a command to create a new prosthesis in the workshop domain, including details such as serial number, type, patient name, clinic name, accumulated cycles, cycle limit, last service date, status, battery level, sensor status, K-level, socket type, knee type, foot type, and associated clinical professional ID. This command encapsulates the necessary information for creating a prosthesis entity in the system.
/// </summary>
/// <param name="SerialNumber"></param>
/// <param name="Type"></param>
/// <param name="PatientName"></param>
/// <param name="ClinicName"></param>
/// <param name="AccumulatedCycles"></param>
/// <param name="CycleLimit"></param>
/// <param name="LastService"></param>
/// <param name="Status"></param>
/// <param name="BatteryLevel"></param>
/// <param name="SensorStatus"></param>
/// <param name="KLevel"></param>
/// <param name="SocketType"></param>
/// <param name="KneeType"></param>
/// <param name="FootType"></param>
/// <param name="ClinicalProfessionalId"></param>

public record CreateProsthesisCommand(
    SerialNumber SerialNumber,
    string Type,
    string PatientName,
    string ClinicName,
    int AccumulatedCycles,
    int CycleLimit,
    string LastService,
    ProsthesisStatus Status,
    int BatteryLevel,
    SensorStatus SensorStatus,
    WorkshopKLevel KLevel,
    string SocketType,
    string KneeType,
    string FootType,
    int? ClinicalProfessionalId = null);