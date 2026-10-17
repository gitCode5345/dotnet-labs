using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

/// <summary>
/// Subscriber with internal state that counts Critical readings.
/// Each instance keeps its own independent count.
/// </summary>
public class CriticalCounterSubscriber
{
    /// <summary>
    /// The number of Critical readings seen so far.
    /// </summary>
    public int CriticalCount { get; private set; }

    /// <summary>
    /// Handler for <see cref="TelemetryMonitor.OnStatusEvaluated"/>.
    /// </summary>
    /// <param name="reading">The evaluated reading.</param>
    /// <param name="status">The safety status of the reading.</param>
    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical)
        {
            CriticalCount++;
        }
    }
}
