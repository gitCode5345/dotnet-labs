using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Maps each <see cref="SensorType"/> to its evaluation strategy.
/// Replaces the former switch over the sensor type with a lookup in a dictionary.
/// </summary>
public class SensorEvaluatorRegistry
{
    private readonly Dictionary<SensorType, ISensorEvaluator> _evaluators = new();

    /// <summary>
    /// Registers (or replaces) the evaluator for the given sensor type.
    /// </summary>
    /// <param name="type">The sensor type.</param>
    /// <param name="evaluator">The evaluation strategy for that type.</param>
    public void Register(SensorType type, ISensorEvaluator evaluator)
    {
        _evaluators[type] = evaluator;
    }

    /// <summary>
    /// Registers (or replaces) the evaluator for the given sensor type using a delegate.
    /// The delegate is wrapped in <see cref="FuncSensorEvaluator"/>, so the registry
    /// still stores only <see cref="ISensorEvaluator"/> instances.
    /// </summary>
    /// <param name="type">The sensor type.</param>
    /// <param name="evaluatorFunc">A lambda or method that converts a value to a safety status.</param>
    public void Register(SensorType type, Func<double, SafetyStatus> evaluatorFunc)
    {
        _evaluators[type] = new FuncSensorEvaluator(evaluatorFunc);
    }

    /// <summary>
    /// Determines the safety level for a reading of the given sensor type.
    /// </summary>
    /// <param name="type">The sensor's physical quantity type.</param>
    /// <param name="value">The measured value.</param>
    /// <returns>The safety level of the reading.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no evaluator is registered for the type.</exception>
    public SafetyStatus Evaluate(SensorType type, double value)
    {
        if (!_evaluators.TryGetValue(type, out var evaluator))
        {
            throw new InvalidOperationException(
                $"No evaluator is registered for sensor type {type}");
        }

        return evaluator.Evaluate(value);
    }
}
