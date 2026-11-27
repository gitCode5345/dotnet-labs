// Data/DeviceSeeder.cs  (Крок 8.3: заповнення поля Phase)
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

namespace IoTTelemetryLab.Data;

public static class DeviceSeeder
{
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
