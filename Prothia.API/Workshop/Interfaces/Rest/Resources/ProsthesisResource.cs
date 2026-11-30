namespace Prothia.API.Workshop.Interfaces.Rest.Resources;

/// <summary>
/// Represents the REST response payload for a prosthesis.
/// </summary>
/// <param name="Id">The unique identifier of the prosthesis.</param>
/// <param name="SerialNumber">The unique serial number identifying the prosthesis.</param>
/// <param name="Type">The model or structural type of the prosthesis.</param>
/// <param name="PatientName">The full name of the assigned patient.</param>
/// <param name="ClinicName">The name of the clinic managing the prosthesis.</param>
/// <param name="AccumulatedCycles">The total accumulated usage cycles of the prosthesis.</param>
/// <param name="CycleLimit">The maximum cycle threshold before maintenance is required.</param>
/// <param name="LastService">The date or record of the last maintenance service.</param>
/// <param name="Status">The current operational or storage status of the prosthesis.</param>
/// <param name="BatteryLevel">The current battery charge percentage.</param>
/// <param name="SensorStatus">The current connectivity status of the embedded sensors.</param>
/// <param name="KLevel">The Medicare functional classification level (K-level) assigned to the prosthesis.</param>
/// <param name="SocketType">The type or model of the prosthetic socket.</param>
/// <param name="KneeType">The type or model of the prosthetic knee joint.</param>
/// <param name="FootType">The type or model of the prosthetic foot.</param>

public record ProsthesisResource(
    int Id,
    string SerialNumber,
    string Type,
    string PatientName,
    string ClinicName,
    int AccumulatedCycles,
    int CycleLimit,
    string LastService,
    string Status,
    int BatteryLevel,
    string SensorStatus,
    string KLevel,
    string SocketType,
    string KneeType,
    string FootType);