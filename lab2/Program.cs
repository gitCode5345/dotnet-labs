using IoTTelemetryLab.Data;
using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Monitoring;
using IoTTelemetryLab.Monitoring.Subscribers;
using IoTTelemetryLab.Processing;

const string deviceId = "sensor-07";
const SensorType sensorType = SensorType.CO2;

// Task A: class-based evaluator registered without changing any existing code
var registry = EvaluatorSetup.CreateDefaultRegistry();
registry.Register(SensorType.CO2, new Co2Evaluator());

// Task B (step 2): the same sensor type evaluated by a lambda (Func) instead of a class
var funcRegistry = EvaluatorSetup.CreateDefaultRegistry();
funcRegistry.Register(SensorType.CO2, value => value switch
{
    > 2000 => SafetyStatus.Critical,
    > 1000 => SafetyStatus.Warning,
    _ => SafetyStatus.Normal
});

// Both approaches must be interchangeable: same statuses for the same values
Console.WriteLine("CO2 evaluator check (class vs Func):");
double[] samples = { 400, 999, 1000, 1000.1, 1500, 2000, 2000.1, 3000 };
bool allEqual = true;
foreach (var sample in samples)
{
    var byClass = registry.Evaluate(sensorType, sample);
    var byFunc = funcRegistry.Evaluate(sensorType, sample);
    bool same = byClass == byFunc;
    allEqual &= same;
    Console.WriteLine($"  {sample,7} ppm -> class: {byClass,-8} Func: {byFunc,-8} {(same ? "OK" : "MISMATCH")}");
}
Console.WriteLine(allEqual ? "Results match.\n" : "WARNING: results differ!\n");

var monitor = new TelemetryMonitor(registry, sensorType);

var counter = new CriticalCounterSubscriber();
var stopper = new CriticalStopSubscriber(monitor, limit: 3);

// Multicast: several independent subscribers on one event
monitor.OnStatusEvaluated += ConsoleAlertSubscriber.OnStatusEvaluated;
monitor.OnStatusEvaluated += counter.OnStatusEvaluated;
monitor.OnStatusEvaluated += stopper.OnStatusEvaluated;

var rawData = TelemetryGenerator.GenerateRawBatch(deviceId, count: 50, minValue: 400, maxValue: 3000);
Console.WriteLine($"Readings received: {rawData.Count}");

var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();
Console.WriteLine($"After cleaning: {cleaned.Count}\n");

int processed = 0;
foreach (var reading in cleaned)
{
    monitor.Process(reading);
    processed++;

    if (stopper.StopRequested)
        break;
}

Console.WriteLine($"\nProcessed readings: {processed} of {cleaned.Count}");
Console.WriteLine($"Critical states counted by the subscriber: {counter.CriticalCount}");

// Post-factum analytics over the whole cleaned collection (a different use of the same registry)
int criticalCount = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Critical, registry);
int warningCount = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Warning, registry);
Console.WriteLine($"Critical readings: {criticalCount}, warnings: {warningCount}");

var averages = TelemetryAnalytics.MovingAverage(cleaned, windowSize: 5).ToList();
Console.WriteLine($"Moving average (first 3 windows): " +
    string.Join(", ", averages.Take(3).Select(a => a.ToString("F2"))));

double criticalPercentage = TelemetryAnalytics.CriticalPercentage(cleaned, sensorType, registry);
Console.WriteLine($"Critical percentage: {criticalPercentage}%");
