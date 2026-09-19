using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Safety level of a telemetry reading.
/// </summary>
public enum SafetyStatus { Normal, Warning, Critical }

/// <summary>
/// Evaluates the safety status of a sensor reading based on its type and value,
/// using relational and logical patterns in a switch expression.
/// </summary>
public static class StatusEvaluator
{
    /// <summary>
    /// Determines the safety level (<see cref="SafetyStatus"/>) for a reading of the given sensor type.
    /// </summary>
    /// <param name="type">The sensor's physical quantity type.</param>
    /// <param name="value">The measured value.</param>
    /// <returns>The safety level of the reading.</returns>
    public static SafetyStatus Evaluate(SensorType type, double value) => type switch
    {
        SensorType.Temperature => value switch
        {
            < 0 or > 80 => SafetyStatus.Critical,
            >= 60 and <= 80 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        SensorType.Vibration => value switch
        {
            > 5.0 => SafetyStatus.Critical,
            > 2.5 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        // Voltage: going outside 200-240 V risks equipment damage (Critical);
        // deviating outside 210-230 V is a warning of unstable power supply (Warning).
        SensorType.Voltage => value switch
        {
            < 200 or > 240 => SafetyStatus.Critical,
            < 210 or > 230 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
