// Data/DeviceSeeder.cs  (Крок 8.3: заповнення поля Phase)
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Provides methods to seed the database with initial device and telemetry data, 
/// including generating raw readings and cleaning them before insertion.
/// </summary>
public static class DeviceSeeder
{
    /// <summary>
    /// Seeds a device with the specified name and generates a batch of telemetry readings for it. 
    /// The readings are cleaned to remove invalid values before being saved to the database. 
    /// Each reading is assigned a random phase value (1, 2, or 3).
    /// </summary>
    /// <param name="context">The database context to use for seeding.</param>
    /// <param name="deviceName">The name of the device to seed.</param>
    /// <param name="readingCount">The number of readings to generate.</param>
    /// <param name="minValue">The minimum value for the generated readings.</param>
    /// <param name="maxValue">The maximum value for the generated readings.</param>
    public static void SeedDevice(
        AppDbContext context, string deviceName, int readingCount, double minValue, double maxValue)
    {
        var device = new Device { Name = deviceName };
        context.Devices.Add(device);
        context.SaveChanges();

        var rawData = TelemetryGenerator.GenerateRawBatch(deviceName, readingCount, minValue, maxValue);
        var cleaned = TelemetryCleaner.RemoveInvalid(rawData);

        foreach (var reading in cleaned)
        {
            device.Records.Add(new TelemetryRecord
            {
                Value = reading.Value,
                Timestamp = reading.Timestamp,
                DeviceId = device.Id,
                Phase = Random.Shared.Next(1, 4)   // випадково 1, 2 або 3 (верхня межа не входить)
            });
        }

        context.SaveChanges();
    }
}
