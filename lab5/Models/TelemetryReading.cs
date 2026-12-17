namespace IoTTelemetryLab.Models;

/// <summary>
/// An immutable telemetry reading from a sensor: device identifier, measured value, and timestamp.
/// </summary>
/// <param name="DeviceId">Identifier of the sensor device.</param>
/// <param name="Value">The measured value (may be invalid: NaN or the -999 error marker).</param>
/// <param name="Timestamp">The time the reading was recorded.</param>
public readonly record struct TelemetryReading(
    string DeviceId,
    double Value,
    DateTime Timestamp);
    