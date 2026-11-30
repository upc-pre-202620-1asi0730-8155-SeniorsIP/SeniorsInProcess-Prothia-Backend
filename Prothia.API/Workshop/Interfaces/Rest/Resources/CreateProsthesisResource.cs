using System.ComponentModel.DataAnnotations;
using Prothia.API.Workshop.Domain.Model.Aggregates;

namespace Prothia.API.Workshop.Interfaces.Rest.Resources;

/// <summary>
/// Represents the REST request payload for registering a new prosthesis.
/// </summary>
/// <param name="SerialNumber">The unique serial number identifying the prosthesis.</param>
/// <param name="Type">The model or structural type of the prosthesis.</param>
/// <param name="PatientName">The optional full name of the assigned patient.</param>
/// <param name="ClinicName">The optional name of the clinic managing the prosthesis.</param>
/// <param name="AccumulatedCycles">The initial accumulated usage cycles of the prosthesis.</param>
/// <param name="CycleLimit">The maximum cycle threshold before maintenance is required.</param>
/// <param name="LastService">The optional date or record of the last maintenance service.</param>
/// <param name="Status">The initial operational or storage status of the prosthesis.</param>
/// <param name="BatteryLevel">The initial battery charge percentage.</param>
/// <param name="SensorStatus">The initial connectivity status of the embedded sensors.</param>
/// <param name="KLevel">The Medicare functional classification level (K-level) assigned to the prosthesis.</param>
/// <param name="SocketType">The optional type or model of the prosthetic socket.</param>
/// <param name="KneeType">The optional type or model of the prosthetic knee joint.</param>
/// <param name="FootType">The optional type or model of the prosthetic foot.</param>

public record CreateProsthesisResource(
    [Required(ErrorMessage = "RequiredSerialNumber")]
    string SerialNumber,
    [Required(ErrorMessage = "RequiredProsthesisType")]
    string Type,
    string? PatientName = "",
    string? ClinicName = "",
    [Range(0, int.MaxValue, ErrorMessage = "InvalidAccumulatedCycles")]
    int AccumulatedCycles = 0,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidCycleLimit")]
    int CycleLimit = 800000,
    string? LastService = "",
    [Required(ErrorMessage = "RequiredProsthesisStatus")]
    string Status = "optimal",
    [Range(Prosthesis.BatteryLevelMin, Prosthesis.BatteryLevelMax, ErrorMessage = "InvalidBatteryLevel")]
    int BatteryLevel = 100,
    [Required(ErrorMessage = "RequiredSensorStatus")]
    string SensorStatus = "online",
    [Required(ErrorMessage = "RequiredKLevel")]
    string KLevel = "K3",
    string? SocketType = "",
    string? KneeType = "",
    string? FootType = "");
