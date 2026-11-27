using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

/// <summary>
/// Stateless subscriber that prints a console alert for Critical readings.
/// </summary>
public static class ConsoleAlertSubscriber
{
    /// <summary>
    /// Handler for <see cref="TelemetryMonitor.OnStatusEvaluated"/>.
    /// </summary>
    /// <param name="reading">The evaluated reading.</param>
    /// <param name="status">The safety status of the reading.</param>
    public static void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical)
        {
            Console.WriteLine(
                $"[CRITICAL] {reading.DeviceId} at {reading.Timestamp:HH:mm:ss}: {reading.Value}");
        }
    }
}
