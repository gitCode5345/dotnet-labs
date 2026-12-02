// Models/Device.cs
namespace IoTTelemetryLab.Models;

/// <summary>
/// Represents a device that generates telemetry data, with a unique identifier, name, and a collection of associated telemetry records.
/// </summary>
public class Device
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<TelemetryRecord> Records { get; set; } = new();
}
