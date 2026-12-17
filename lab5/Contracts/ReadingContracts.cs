// Contracts/ReadingContracts.cs
namespace IoTTelemetryLab.Contracts;

/// <summary>Request body for adding a reading; the timestamp is optional.</summary>
public record CreateReadingRequest(double Value, DateTime? Timestamp);

/// <summary>A telemetry reading returned by the API.</summary>
public record ReadingResponse(int Id, int DeviceId, double Value, DateTime Timestamp);

/// <summary>Statistics of the readings of one phase (variant 3, task A).</summary>
// Варіант 3, ендпоінт А
public record PhaseStatsResponse(
    int Phase, int TotalCount,
    ReadingResponse? Earliest, ReadingResponse? Latest,
    int OutsideRangeCount);

/// <summary>A device with its newest readings of one phase (variant 3, task B).</summary>
// Варіант 3, ендпоінт Б
public record PhaseReadingsResponse(
    int DeviceId, string DeviceName, int Phase,
    int Count, List<ReadingResponse> Readings);
