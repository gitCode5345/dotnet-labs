using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring;

/// <summary>
/// Evaluates incoming readings and announces the result through an event.
/// The monitor does not know who is subscribed or what the subscribers do.
/// </summary>
public class TelemetryMonitor
{
    private readonly SensorEvaluatorRegistry _registry;
    private readonly SensorType _sensorType;

    /// <summary>
    /// Raised after each reading is evaluated. Outside this class subscribers can only
    /// use += and -=; they cannot invoke the event or replace other subscribers.
    /// </summary>
    public event Action<TelemetryReading, SafetyStatus>? OnStatusEvaluated;

    /// <summary>
    /// Creates a monitor for one sensor type.
    /// </summary>
    /// <param name="registry">The registry that provides evaluators.</param>
    /// <param name="sensorType">The type of sensor whose readings are processed.</param>
    public TelemetryMonitor(SensorEvaluatorRegistry registry, SensorType sensorType)
    {
        _registry = registry;
        _sensorType = sensorType;
    }

    /// <summary>
    /// Evaluates the reading and notifies all subscribers.
    /// </summary>
    /// <param name="reading">The reading to process.</param>
    public void Process(TelemetryReading reading)
    {
        var status = _registry.Evaluate(_sensorType, reading.Value);
        OnStatusEvaluated?.Invoke(reading, status);
    }
}
