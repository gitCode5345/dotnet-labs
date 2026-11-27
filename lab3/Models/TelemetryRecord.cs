// Models/TelemetryRecord.cs  (Крок 8: додано поле Phase - варіант 3)
namespace IoTTelemetryLab.Models;

/// <summary>
/// Represents a telemetry record associated with a device, including the measured value, timestamp, phase, and a reference to the device it belongs to.
/// </summary>
public class TelemetryRecord
{
    public int Id { get; set; }
    public double Value { get; set; }
    public DateTime Timestamp { get; set; }
    public int Phase { get; set; }          // варіант 3: фаза 1, 2 або 3
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
}
