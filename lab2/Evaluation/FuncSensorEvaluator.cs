using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Adapter that lets a <see cref="Func{T, TResult}"/> delegate (for example, a lambda)
/// be used wherever an <see cref="ISensorEvaluator"/> is expected.
/// </summary>
public class FuncSensorEvaluator : ISensorEvaluator
{
    private readonly Func<double, SafetyStatus> _func;

    /// <summary>
    /// Creates an adapter around the given evaluation function.
    /// </summary>
    /// <param name="func">The function that converts a measured value to a safety status.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="func"/> is null.</exception>
    public FuncSensorEvaluator(Func<double, SafetyStatus> func)
    {
        _func = func ?? throw new ArgumentNullException(nameof(func));
    }

    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => _func(value);
}
