using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

const string deviceId = "sensor-07";
const SensorType sensorType = SensorType.Voltage;

var rawData = TelemetryGenerator.GenerateRawBatch(deviceId, count: 50, minValue: 180, maxValue: 260);
Console.WriteLine($"Readings received: {rawData.Count}");

var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();
Console.WriteLine($"After cleaning: {cleaned.Count}");

int criticalCount = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Critical);
int warningCount = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Warning);
Console.WriteLine($"Critical readings: {criticalCount}, warnings: {warningCount}");

var averages = TelemetryAnalytics.MovingAverage(cleaned, windowSize: 5).ToList();
Console.WriteLine($"Moving average (first 3 windows): " +
    string.Join(", ", averages.Take(3).Select(a => a.ToString("F2"))));

double criticalPercentage = TelemetryAnalytics.CriticalPercentage(cleaned, sensorType);
Console.WriteLine($"Critical percentage: {criticalPercentage}%");
