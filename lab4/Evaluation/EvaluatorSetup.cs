using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Configures which evaluation strategy corresponds to which sensor type.
/// </summary>
public static class EvaluatorSetup
{
    /// <summary>
    /// Creates a registry filled with the standard evaluators.
    /// </summary>
    /// <returns>A registry with evaluators for temperature, vibration and voltage.</returns>
    public static SensorEvaluatorRegistry CreateDefaultRegistry()
    {
        var registry = new SensorEvaluatorRegistry();

        registry.Register(SensorType.Temperature, new TemperatureEvaluator());
        registry.Register(SensorType.Vibration, new VibrationEvaluator());
        registry.Register(SensorType.Voltage, new VoltageEvaluator());

        return registry;
    }
}
