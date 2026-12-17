// Models/DeviceSummary.cs
namespace IoTTelemetryLab.Models;

/// <summary>
/// Projection result: a device with the number of its telemetry records.
/// Read-only data that is never tracked by the EF Core change tracker.
/// </summary>
/// <param name="Id">Identifier of the device.</param>
/// <param name="Name">Name of the device.</param>
/// <param name="RecordsCount">Number of telemetry records that belong to the device.</param>
public record DeviceSummary(int Id, string Name, int RecordsCount);
