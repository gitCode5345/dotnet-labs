using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Evaluation strategy for CO2 level sensors (ppm).
/// Individual assignment A (variant 3): added without modifying any existing class.
/// </summary>
public class Co2Evaluator : ISensorEvaluator
{
    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => value switch
    {
        // CO2: above 2000 ppm is dangerous (Critical);
        // above 1000 ppm indicates poor ventilation (Warning).
        > 2000 => SafetyStatus.Critical,
        > 1000 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
