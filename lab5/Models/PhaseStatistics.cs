// Models/PhaseStatistics.cs  (варіант 3, завдання А)
namespace IoTTelemetryLab.Models;

/// <summary>
/// Statistics of the readings that belong to one phase: total count, the earliest and
/// the latest reading, and how many readings lie outside the allowed range.
/// For an empty selection TotalCount and OutsideRangeCount are 0 and Earliest/Latest are null.
/// </summary>
/// <param name="Phase">The phase (1, 2 or 3) the statistics were calculated for.</param>
/// <param name="TotalCount">Total number of readings of the phase.</param>
/// <param name="Earliest">The reading with the smallest timestamp, or null if there are no readings.</param>
/// <param name="Latest">The reading with the largest timestamp, or null if there are no readings.</param>
/// <param name="OutsideRangeCount">Number of readings whose value is outside the allowed range.</param>
public record PhaseStatistics(
    int Phase,
    int TotalCount,
    TelemetryRecord? Earliest,
    TelemetryRecord? Latest,
    int OutsideRangeCount);
