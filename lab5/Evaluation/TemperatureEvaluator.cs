using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Evaluation strategy for temperature sensors,
/// using relational and logical patterns in a switch expression.
/// </summary>
public class TemperatureEvaluator : ISensorEvaluator
{
    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => value switch
    {
        < 0 or > 80 => SafetyStatus.Critical,
        >= 60 and <= 80 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
