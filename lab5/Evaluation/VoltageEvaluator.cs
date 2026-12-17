using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Evaluation strategy for voltage sensors.
/// </summary>
public class VoltageEvaluator : ISensorEvaluator
{
    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => value switch
    {
        // Voltage: going outside 200-240 V risks equipment damage (Critical);
        // deviating outside 210-230 V is a warning of unstable power supply (Warning).
        < 200 or > 240 => SafetyStatus.Critical,
        < 210 or > 230 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
