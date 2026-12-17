// Data/DeviceSeeder.cs
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Provides methods to seed the database with initial device and telemetry data through the repository:
/// raw readings are generated, cleaned of invalid values and then saved.
/// </summary>
public static class DeviceSeeder
{
    /// <summary>
    /// Creates a device with the specified name and saves a batch of generated telemetry readings for it.
    /// Invalid readings are removed before saving. Each reading is assigned a random phase value (1, 2, or 3).
    /// </summary>
    /// <param name="repository">The repository used to save the data.</param>
    /// <param name="deviceName">The name of the device to create.</param>
    /// <param name="readingCount">The number of readings to generate.</param>
    /// <param name="minValue">The minimum value for the generated readings.</param>
    /// <param name="maxValue">The maximum value for the generated readings.</param>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>The number of readings actually saved (the cleaner drops invalid ones).</returns>
    public static async Task<int> SeedAsync(ITelemetryRepository repository, string deviceName,
        int readingCount, double minValue, double maxValue, CancellationToken ct = default)
    {
        var device = await repository.AddDeviceAsync(deviceName, ct);

        var raw = TelemetryGenerator.GenerateRawBatch(deviceName, readingCount, minValue, maxValue);
        var cleaned = TelemetryCleaner.RemoveInvalid(raw).ToList();

        var records = cleaned.Select(r => new TelemetryRecord
        {
            Value = r.Value,
            Timestamp = r.Timestamp,
            Phase = Random.Shared.Next(1, 4)   // варіант 3: фаза 1, 2 або 3 (верхня межа не входить)
        }).ToList();

        await repository.AddReadingsAsync(device.Id, records, ct);
        return records.Count;
    }
}
