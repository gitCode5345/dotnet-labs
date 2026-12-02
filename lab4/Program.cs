using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// ===== ФАЗА 1. РЕЄСТРАЦІЯ СЛУЖБ =====

// [1] Builder: створює конфігурацію (appsettings.json, змінні середовища,
//     аргументи), журналювання та порожній контейнер builder.Services
var builder = Host.CreateApplicationBuilder(args);

// [2] Рядок підключення з appsettings.json; шлях до файлу бази робимо
//     абсолютним (відносно папки з .exe)
var csb = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Не знайдено ConnectionStrings:Default в appsettings.json"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);

// [3] AppDbContext: як створювати контекст (замінює колишній OnConfiguring)
builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog,
           new[] { DbLoggerCategory.Database.Command.Name },
           LogLevel.Information));

// [4] Репозиторій: "хто просить ITelemetryRepository, отримує TelemetryRepository"
builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();

// [5] Налаштування: секція "Telemetry" з JSON -> клас TelemetrySettings
builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));

// ===== ФАЗА 2. ПОБУДОВА =====

// [6] Реєстрації зафіксовано, контейнер створено
using var host = builder.Build();

// ===== ФАЗА 3. ВИКОРИСТАННЯ =====

// [7] Scoped-служби живуть у межах scope. У вебзастосунку кожен HTTP-запит
//     отримує свій scope автоматично, у консольному створюємо один вручну
using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

// [8] Створюємо базу й застосовуємо міграції (не залежить від dotnet ef database update)
await services.GetRequiredService<AppDbContext>().Database.MigrateAsync();

// [9] Просимо в контейнера готові об'єкти
var repository = services.GetRequiredService<ITelemetryRepository>();
var settings = services.GetRequiredService<IOptions<TelemetrySettings>>().Value;

// [10] Наповнення (лише якщо база порожня), параметри беремо з конфігурації
if ((await repository.GetAllDevicesAsync()).Count == 0)
{
    foreach (var name in new[] { "sensor-07", "sensor-12", "sensor-19" })
    {
        var saved = await DeviceSeeder.SeedAsync(
            repository, name, settings.ReadingCount, settings.MinValue, settings.MaxValue);
        Console.WriteLine($"Створено '{name}'. Згенеровано: {settings.ReadingCount}, збережено: {saved}");
    }
}

// === Демонстрація 1: N+1, окремий запит на кожен пристрій ===
Console.WriteLine("\n--- N+1 ---");
SqlCommandCounter.Reset();
var devices = await repository.GetAllDevicesAsync();
foreach (var d in devices)
{
    var count = await repository.CountRecordsAsync(d.Id);
    Console.WriteLine($"  {d.Name}: {count}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 2: проєкція, той самий результат одним запитом ===
Console.WriteLine("\n--- Проєкція ---");
SqlCommandCounter.Reset();
var summaries = await repository.GetSummariesAsync();
foreach (var s in summaries)
{
    Console.WriteLine($"  {s.Name}: {s.RecordsCount}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 3: Include, пристрій разом з усіма показами ===
Console.WriteLine("\n--- Include ---");
SqlCommandCounter.Reset();
var withRecords = await repository.GetDeviceWithRecordsAsync(summaries[0].Id);
Console.WriteLine($"  '{withRecords?.Name}': показів {withRecords?.Records.Count}, SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 4: CRUD на тимчасовому пристрої (стан бази не змінюється) ===
Console.WriteLine("\n--- CRUD ---");
var temp = await repository.AddDeviceAsync("temp-sensor");
await repository.RenameDeviceAsync(temp.Id, "temp-sensor-renamed");
Console.WriteLine($"  Видалено: {await repository.DeleteDeviceAsync(temp.Id)}");

// === Варіант 3, завдання А: статистика за фазою ===
Console.WriteLine($"\n--- Варіант 3, А: статистика за фазами (допустимо {settings.LowLimit}-{settings.HighLimit} В) ---");
foreach (var phase in new[] { 1, 2, 3 })
{
    var stats = await repository.GetPhaseStatisticsAsync(phase, settings.LowLimit, settings.HighLimit);
    if (stats.TotalCount == 0)
    {
        Console.WriteLine($"  Фаза {phase}: немає даних");
        continue;
    }

    Console.WriteLine($"  Фаза {phase}: показів {stats.TotalCount}, " +
        $"найраніший {stats.Earliest?.Timestamp:HH:mm:ss} ({stats.Earliest?.Value:F2} В), " +
        $"найпізніший {stats.Latest?.Timestamp:HH:mm:ss} ({stats.Latest?.Value:F2} В), " +
        $"поза діапазоном: {stats.OutsideRangeCount}");
}

// === Варіант 3, завдання Б: пристрій з N найновішими показами фази (Include + Where + OrderByDescending + Take) ===
Console.WriteLine($"\n--- Варіант 3, Б: {settings.LatestRecordsCount} найновіших показів фази ---");
foreach (var phase in new[] { 1, 2, 3 })
{
    SqlCommandCounter.Reset();
    var latest = await repository.GetDeviceWithLatestPhaseRecordsAsync(
        summaries[0].Id, phase, settings.LatestRecordsCount);
    var sqlCount = SqlCommandCounter.Count;

    if (latest is null)
    {
        Console.WriteLine($"  Пристрою з Id={summaries[0].Id} немає");
        continue;
    }

    Console.WriteLine($"  '{latest.Name}', фаза {phase}: отримано показів {latest.Records.Count}, SQL-команд: {sqlCount}");
    foreach (var r in latest.Records)
    {
        Console.WriteLine($"    {r.Timestamp:HH:mm:ss}  {r.Value:F2} В  (фаза {r.Phase})");
    }
}

// Порожня вибірка (фази 99 не існує) не дає винятку
var empty = await repository.GetDeviceWithLatestPhaseRecordsAsync(
    summaries[0].Id, phase: 99, count: settings.LatestRecordsCount);
Console.WriteLine($"  Фаза 99 (порожня вибірка): показів {empty?.Records.Count}");
