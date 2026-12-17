// Settings/TelemetrySettings.cs
namespace IoTTelemetryLab.Settings;

/// <summary>
/// Typed mapping of the "Telemetry" section of appsettings.json (Options pattern).
/// Property names must match the JSON keys; the default values are used when a key is missing.
/// </summary>
public class TelemetrySettings
{
    /// <summary>Number of raw readings generated for each device.</summary>
    public int ReadingCount { get; set; } = 50;

    /// <summary>Lower bound of the generated voltage values (variant 3: 190 V).</summary>
    public double MinValue { get; set; } = 190;

    /// <summary>Upper bound of the generated voltage values (variant 3: 250 V).</summary>
    public double MaxValue { get; set; } = 250;

    /// <summary>Lower bound of the allowed voltage range (variant 3: 210 V).</summary>
    public double LowLimit { get; set; } = 210;

    /// <summary>Upper bound of the allowed voltage range (variant 3: 230 V).</summary>
    public double HighLimit { get; set; } = 230;

    /// <summary>How many of the newest readings of a phase are returned by task B (N).</summary>
    public int LatestRecordsCount { get; set; } = 5;
}
