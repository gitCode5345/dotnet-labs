using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

/// <summary>
/// Individual assignment B (variant 3): stops processing after the Nth Critical reading
/// (N = 3 by default) by unsubscribing itself from the event (-=) and raising a stop flag.
/// </summary>
public class CriticalStopSubscriber
{
    private readonly TelemetryMonitor _monitor;
    private readonly int _limit;
    private int _criticalCount;

    /// <summary>
    /// True once the Critical limit has been reached and processing should stop.
    /// </summary>
    public bool StopRequested { get; private set; }

    /// <summary>
    /// Creates the subscriber for the given monitor.
    /// </summary>
    /// <param name="monitor">The monitor this subscriber is attached to (needed to unsubscribe).</param>
    /// <param name="limit">The number of Critical readings after which processing stops.</param>
    public CriticalStopSubscriber(TelemetryMonitor monitor, int limit = 3)
    {
        _monitor = monitor;
        _limit = limit;
    }

    /// <summary>
    /// Handler for <see cref="TelemetryMonitor.OnStatusEvaluated"/>.
    /// </summary>
    /// <param name="reading">The evaluated reading.</param>
    /// <param name="status">The safety status of the reading.</param>
    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status != SafetyStatus.Critical)
            return;

        _criticalCount++;

        if (_criticalCount >= _limit)
        {
            // Unsubscribe from the event: this handler will not be called again.
            _monitor.OnStatusEvaluated -= OnStatusEvaluated;
            StopRequested = true;
            Console.WriteLine(
                $"[STOP] {_limit} critical readings reached at {reading.Timestamp:HH:mm:ss}. Processing stopped.");
        }
    }
}
