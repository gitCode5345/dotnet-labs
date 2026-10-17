using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Responsible for cleaning the raw reading stream from values caused by hardware errors.
/// </summary>
public static class TelemetryCleaner
{
    private const double ErrorMarker = -999.0;

    /// <summary>
    /// Filters out invalid readings: NaN values (ADC noise) and the -999 broken-contact marker.
    /// </summary>
    /// <param name="raw">The input sequence of raw readings.</param>
    /// <returns>A sequence of readings with invalid values removed.</returns>
    public static IEnumerable<TelemetryReading> RemoveInvalid(
        IEnumerable<TelemetryReading> raw)
    {
        return raw.Where(r =>
            !double.IsNaN(r.Value) &&
            r.Value != ErrorMarker);
    }
}
