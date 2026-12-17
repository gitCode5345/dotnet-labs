using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Strategy contract: converts a measured value into a <see cref="SafetyStatus"/>.
/// Each sensor type has its own implementation, so the sensor type is not a parameter.
/// </summary>
public interface ISensorEvaluator
{
    /// <summary>
    /// Determines the safety level for the given measured value.
    /// </summary>
    /// <param name="value">The measured value.</param>
    /// <returns>The safety level of the reading.</returns>
    SafetyStatus Evaluate(double value);
}
