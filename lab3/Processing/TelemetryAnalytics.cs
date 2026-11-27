using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Analytical LINQ queries over the cleaned telemetry stream.
/// </summary>
public static class TelemetryAnalytics
{
    /// <summary>
    /// Counts the readings that have the given safety status.
    /// </summary>
    /// <param name="readings">The cleaned telemetry readings.</param>
    /// <param name="type">The sensor type.</param>
    /// <param name="target">The safety status to count.</param>
    /// <param name="registry">The registry that provides the evaluator for the given sensor type.</param>
    /// <returns>The number of readings with the specified status.</returns>
    public static int CountByStatus(
        IEnumerable<TelemetryReading> readings,
        SensorType type,
        SafetyStatus target,
        SensorEvaluatorRegistry registry)
    {
        return readings.Count(r => registry.Evaluate(type, r.Value) == target);
    }

    /// <summary>
    /// Computes the moving average of telemetry values over a window of the given size.
    /// </summary>
    /// <param name="readings">The cleaned telemetry readings.</param>
    /// <param name="windowSize">The averaging window size.</param>
    /// <returns>A sequence of average values, one per window.</returns>
    public static IEnumerable<double> MovingAverage(
        IEnumerable<TelemetryReading> readings, int windowSize)
    {
        var values = readings.Select(r => r.Value).ToList();

        for (int i = 0; i <= values.Count - windowSize; i++)
        {
            yield return values.Skip(i).Take(windowSize).Average();
        }
    }

    // Individual assignment (variant 3): percentage of Critical readings out of the
    // total number of cleaned readings. LINQ methods used: Count, ToList.
    /// <summary>
    /// Computes the percentage of readings with Critical status among all cleaned readings.
    /// </summary>
    /// <param name="readings">The cleaned telemetry readings.</param>
    /// <param name="type">The sensor type.</param>
    /// <param name="registry">The registry that provides the evaluator for the given sensor type.</param>
    /// <returns>The percentage of Critical readings, rounded to 2 decimal places.</returns>
    public static double CriticalPercentage(
        IEnumerable<TelemetryReading> readings, SensorType type, SensorEvaluatorRegistry registry)
    {
        var list = readings.ToList();
        if (list.Count == 0) return 0;

        int criticalCount = list.Count(r => registry.Evaluate(type, r.Value) == SafetyStatus.Critical);
        return Math.Round((double)criticalCount / list.Count * 100, 2);
    }
}
