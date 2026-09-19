using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Generates test ("raw") telemetry readings simulating a data stream from a sensor,
/// including hardware-level errors.
/// </summary>
public static class TelemetryGenerator
{
    /// <summary>
    /// Generates a batch of raw readings for the specified device. About 10% of the readings
    /// are intentionally made invalid (broken contact -> -999, ADC noise -> NaN).
    /// </summary>
    /// <param name="deviceId">Identifier of the sensor device.</param>
    /// <param name="count">Number of readings to generate.</param>
    /// <param name="minValue">Lower bound of the valid value range.</param>
    /// <param name="maxValue">Upper bound of the valid value range.</param>
    /// <returns>A list of generated readings (including invalid ones).</returns>
    public static List<TelemetryReading> GenerateRawBatch(
        string deviceId, int count, double minValue, double maxValue)
    {
        var random = new Random();
        var readings = new List<TelemetryReading>();
        var baseTime = DateTime.UtcNow;

        for (int i = 0; i < count; i++)
        {
            double value = random.NextDouble() < 0.1
                ? (random.Next(2) == 0 ? -999.0 : double.NaN)
                : Math.Round(minValue + random.NextDouble() * (maxValue - minValue), 2);

            readings.Add(new TelemetryReading(
                DeviceId: deviceId,
                Value: value,
                Timestamp: baseTime.AddSeconds(i * 5)));
        }

        return readings;
    }
}
