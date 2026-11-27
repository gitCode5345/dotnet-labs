using System.Globalization;
using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// Параметри генерації (варіант 3: Напруга, 190-250 В)
const int SensorCount = 5;
const int ReadingCount = 50;
const double MinValue = 190;
const double MaxValue = 250;
const double LowLimit = 210;   // допустимий діапазон 210-230 В
const double HighLimit = 230;
// Має збігатися з HasMaxLength(100) в AppDbContext
const int MaxNameLength = 100;

using var context = new AppDbContext();

while (true)
{
    Console.WriteLine("\n===== МЕНЮ =====");
    Console.WriteLine("  1 - Додати сенсори (Create, крок 5)");
    Console.WriteLine("  2 - Переглянути сенсори та їх покази (Read, крок 6)");
    Console.WriteLine("  3 - Перейменувати сенсор (Update, крок 7.1)");
    Console.WriteLine("  4 - Видалити сенсор з показами (Delete, крок 7.2)");
    Console.WriteLine("  5 - Видалити покази за умовою (Delete, крок 7.3)");
    Console.WriteLine("  6 - Автонаповнення: 5 сенсорів sensor-01..05 (крок 10)");
    Console.WriteLine("  7 - Індивідуальний запит: фаза (варіант 3, крок 10)");
    Console.WriteLine("  0 - Вихід");
    Console.Write("Оберіть пункт: ");

    var menuChoice = Console.ReadLine()?.Trim();

    switch (menuChoice)
    {
        case "1": CreateSensors(context); break;
        case "2": ReadSensors(context); break;
        case "3": RenameSensor(context); break;
        case "4": DeleteSensor(context); break;
        case "5": DeleteRecords(context); break;
        case "6": SeedFiveSensors(context); break;
        case "7": PhaseQuery(context); break;
        case "0": return;
        default: Console.WriteLine("  Невідомий пункт меню."); break;
    }
}

// ===================== Крок 5: Create =====================
static void CreateSensors(AppDbContext db)
{
    Console.WriteLine("\n=== Наповнення бази телеметрією ===");
    Console.WriteLine("Введіть назву сенсора (порожній рядок - завершити введення).\n");

    while (true)
    {
        Console.Write("Назва сенсора: ");
        var name = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(name))
        {
            break;
        }

        if (name.Length > MaxNameLength)
        {
            Console.WriteLine($"  Назва задовга: максимум {MaxNameLength} символів.\n");
            continue;
        }

        // Перевірка: не створюємо дублікат пристрою з такою самою назвою
        var exists = db.Devices.Any(d => d.Name == name);
        if (exists)
        {
            Console.WriteLine($"  Сенсор '{name}' уже є в базі, пропускаємо.\n");
            continue;
        }

        DeviceSeeder.SeedDevice(db, name, ReadingCount, MinValue, MaxValue);
        var savedCount = db.Records.Count(r => r.Device.Name == name);
        Console.WriteLine($"  Сенсор '{name}' створено, додано показів до БД: {savedCount}.\n");
    }

    // Підсумок: що зараз є в базі
    var devices = db.Devices.ToList();
    Console.WriteLine($"\nУсього сенсорів у базі: {devices.Count}");

    foreach (var device in devices)
    {
        // device.Records без .Include() порожня (тема Л7), тому рахуємо окремим запитом
        var recordsCount = db.Records.Count(r => r.DeviceId == device.Id);
        Console.WriteLine($"  Id={device.Id}, Name={device.Name}, показів: {recordsCount}");
    }
}

// ===================== Крок 6: Read =====================
static void ReadSensors(AppDbContext db)
{
    var devices = db.Devices.OrderBy(d => d.Id).ToList();

    if (devices.Count == 0)
    {
        Console.WriteLine("У базі ще немає жодного сенсора. Спочатку наповніть базу.");
        return;
    }

    Console.WriteLine("\n=== Сенсори в базі даних ===");
    foreach (var device in devices)
    {
        var count = db.Records.Count(r => r.DeviceId == device.Id);
        Console.WriteLine($"  [{device.Id}] {device.Name} (показів: {count})");
    }

    while (true)
    {
        Console.Write("\nВведіть Id сенсора (порожній рядок - назад у меню): ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
        {
            break;
        }

        if (!int.TryParse(input, out var id))
        {
            Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
            continue;
        }

        var selected = db.Devices.FirstOrDefault(d => d.Id == id);
        if (selected is null)
        {
            Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
            continue;
        }

        // IQueryable транслюється в SQL (WHERE DeviceId = ... ORDER BY Timestamp)
        var readings = db.Records
            .Where(r => r.DeviceId == selected.Id)
            .OrderBy(r => r.Timestamp)
            .ToList();

        Console.WriteLine($"\n--- Покази сенсора '{selected.Name}' ---");

        if (readings.Count == 0)
        {
            Console.WriteLine("  Показів немає.");
        }
        else
        {
            for (var i = 0; i < readings.Count; i++)
            {
                var r = readings[i];
                Console.WriteLine($"  {i + 1,3}. {r.Timestamp:yyyy-MM-dd HH:mm:ss}  {r.Value,8:F2}  фаза {r.Phase}");
            }
        }

        Console.WriteLine($"Усього показів: {readings.Count}");
    }
}

// ===================== Крок 7.1: Update =====================
static void RenameSensor(AppDbContext db)
{
    while (true)
    {
        var devices = db.Devices.OrderBy(d => d.Id).ToList();

        if (devices.Count == 0)
        {
            Console.WriteLine("У базі ще немає жодного сенсора. Спочатку наповніть базу.");
            return;
        }

        Console.WriteLine("\n=== Сенсори в базі даних ===");
        foreach (var d in devices)
        {
            Console.WriteLine($"  [{d.Id}] {d.Name}");
        }

        Console.Write("\nВведіть Id сенсора для перейменування (порожній рядок - назад у меню): ");
        var idInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(idInput))
        {
            break;
        }

        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
            continue;
        }

        // Сутність завантажується через контекст, тому Change Tracker її відстежує
        var device = db.Devices.FirstOrDefault(d => d.Id == id);
        if (device is null)
        {
            Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
            continue;
        }

        Console.WriteLine($"  Поточна назва: '{device.Name}'");
        Console.Write("  Нова назва (порожній рядок - скасувати): ");
        var newName = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(newName))
        {
            Console.WriteLine("  Перейменування скасовано.");
            continue;
        }

        if (newName.Length > MaxNameLength)
        {
            Console.WriteLine($"  Назва задовга: максимум {MaxNameLength} символів.");
            continue;
        }

        if (newName == device.Name)
        {
            Console.WriteLine("  Нова назва збігається з поточною, змін немає.");
            continue;
        }

        // Дублікат шукаємо серед УСІХ ІНШИХ сенсорів (d.Id != id)
        var nameTaken = db.Devices.Any(d => d.Name == newName && d.Id != id);
        if (nameTaken)
        {
            Console.WriteLine($"  Сенсор з назвою '{newName}' уже існує.");
            continue;
        }

        var oldName = device.Name;
        device.Name = newName;   // змінюємо властивість об'єкта в пам'яті
        db.SaveChanges();        // лише тепер зміна потрапляє в базу

        Console.WriteLine($"  Готово: '{oldName}' -> '{device.Name}'");
    }
}

// ===================== Крок 7.2: Delete (каскад) =====================
static void DeleteSensor(AppDbContext db)
{
    while (true)
    {
        var devices = db.Devices.OrderBy(d => d.Id).ToList();

        if (devices.Count == 0)
        {
            Console.WriteLine("У базі немає жодного сенсора.");
            return;
        }

        Console.WriteLine("\n=== Сенсори в базі даних ===");
        foreach (var d in devices)
        {
            var count = db.Records.Count(r => r.DeviceId == d.Id);
            Console.WriteLine($"  [{d.Id}] {d.Name} (показів: {count})");
        }

        Console.Write("\nВведіть Id сенсора для видалення (порожній рядок - назад у меню): ");
        var idInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(idInput))
        {
            break;
        }

        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
            continue;
        }

        var device = db.Devices.FirstOrDefault(d => d.Id == id);
        if (device is null)
        {
            Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
            continue;
        }

        // Підтвердження: показуємо наслідки ДО видалення
        var recordsCount = db.Records.Count(r => r.DeviceId == id);
        Console.WriteLine($"  Буде видалено сенсор '{device.Name}' та {recordsCount} пов'язаних показів.");
        Console.Write("  Підтвердити видалення? (y/n): ");
        var confirm = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (confirm != "y")
        {
            Console.WriteLine("  Видалення скасовано.");
            continue;
        }

        var totalBefore = db.Records.Count();
        var deviceName = device.Name;

        // Видаляємо лише Device. Покази видалить база завдяки ON DELETE CASCADE
        db.Devices.Remove(device);
        db.SaveChanges();

        // Перевірка цілісності
        var totalAfter = db.Records.Count();
        var ownRecordsLeft = db.Records.Count(r => r.DeviceId == id);
        var orphans = db.Records.Count(r => !db.Devices.Any(d => d.Id == r.DeviceId));

        Console.WriteLine($"\n  Сенсор '{deviceName}' видалено.");
        Console.WriteLine($"  Усього показів у базі: було {totalBefore}, стало {totalAfter} (видалено {totalBefore - totalAfter}).");
        Console.WriteLine($"  Показів видаленого сенсора лишилось: {ownRecordsLeft}.");
        Console.WriteLine($"  Записів без батьківського сенсора (сиріт): {orphans}.");

        if (ownRecordsLeft == 0 && orphans == 0)
        {
            Console.WriteLine("  Цілісність бази збережено.");
        }
        else
        {
            Console.WriteLine("  УВАГА: виявлено порушення цілісності!");
        }
    }
}

// ===================== Крок 7.3: Delete записів за умовою =====================
static void DeleteRecords(AppDbContext db)
{
    while (true)
    {
        var devices = db.Devices.OrderBy(d => d.Id).ToList();

        if (devices.Count == 0)
        {
            Console.WriteLine("У базі немає жодного сенсора.");
            return;
        }

        Console.WriteLine("\n=== Сенсори в базі даних ===");
        foreach (var d in devices)
        {
            var count = db.Records.Count(r => r.DeviceId == d.Id);
            Console.WriteLine($"  [{d.Id}] {d.Name} (показів: {count})");
        }

        // Крок 1: область видалення
        Console.Write("\nId сенсора (0 - усі сенсори, порожній рядок - назад у меню): ");
        var scopeInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(scopeInput))
        {
            break;
        }

        if (!int.TryParse(scopeInput, out var scopeId))
        {
            Console.WriteLine("  Потрібно ввести число.");
            continue;
        }

        // IQueryable - лише ОПИС запиту (відкладене виконання). Умови додаються поступово.
        IQueryable<TelemetryRecord> query = db.Records;
        string scopeTitle = "усіх сенсорів";

        if (scopeId != 0)
        {
            var selected = devices.FirstOrDefault(d => d.Id == scopeId);
            if (selected is null)
            {
                Console.WriteLine($"  Сенсора з Id={scopeId} у базі немає.");
                continue;
            }

            query = query.Where(r => r.DeviceId == scopeId);
            scopeTitle = $"сенсора '{selected.Name}'";
        }

        // Крок 2: умова видалення
        Console.WriteLine("\nУмова видалення показів:");
        Console.WriteLine("  1 - значення нижче порога");
        Console.WriteLine("  2 - значення вище порога");
        Console.WriteLine("  3 - значення в діапазоні [від; до]");
        Console.WriteLine("  4 - покази, зафіксовані раніше за вказану дату");
        Console.Write("Оберіть умову (1-4): ");
        var condition = Console.ReadLine()?.Trim();

        string conditionTitle;

        switch (condition)
        {
            case "1":
                if (!TryReadDouble("  Поріг (видалити покази < поріг): ", out var below)) continue;
                query = query.Where(r => r.Value < below);
                conditionTitle = $"значення < {below.ToString(CultureInfo.InvariantCulture)}";
                break;

            case "2":
                if (!TryReadDouble("  Поріг (видалити покази > поріг): ", out var above)) continue;
                query = query.Where(r => r.Value > above);
                conditionTitle = $"значення > {above.ToString(CultureInfo.InvariantCulture)}";
                break;

            case "3":
                if (!TryReadDouble("  Нижня межа діапазону: ", out var min)) continue;
                if (!TryReadDouble("  Верхня межа діапазону: ", out var max)) continue;
                if (min > max)
                {
                    Console.WriteLine("  Нижня межа не може бути більшою за верхню.");
                    continue;
                }
                query = query.Where(r => r.Value >= min && r.Value <= max);
                conditionTitle = $"значення від {min.ToString(CultureInfo.InvariantCulture)} до {max.ToString(CultureInfo.InvariantCulture)}";
                break;

            case "4":
                if (!TryReadDate("  Дата (yyyy-MM-dd або yyyy-MM-dd HH:mm, UTC): ", out var before))
                    continue;
                query = query.Where(r => r.Timestamp < before);
                conditionTitle = $"зафіксовані раніше {before:yyyy-MM-dd HH:mm}";
                break;

            default:
                Console.WriteLine("  Невідома умова.");
                continue;
        }

        // Крок 3: що саме буде видалено (Count() - момент реального виконання SQL)
        var matchCount = query.Count();

        if (matchCount == 0)
        {
            Console.WriteLine("\n  Покази за цією умовою не знайдено.");
            continue;
        }

        Console.WriteLine($"\n  Знайдено показів: {matchCount} ({scopeTitle}; {conditionTitle})");

        var preview = query.OrderBy(r => r.Timestamp).Take(5).ToList();
        foreach (var r in preview)
        {
            Console.WriteLine($"    Id={r.Id}, сенсор={r.DeviceId}, {r.Timestamp:yyyy-MM-dd HH:mm:ss}, значення={r.Value:F2}");
        }

        if (matchCount > preview.Count)
        {
            Console.WriteLine($"    ... та ще {matchCount - preview.Count}");
        }

        Console.Write($"\n  Видалити {matchCount} показів? (y/n): ");
        var confirm = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (confirm != "y")
        {
            Console.WriteLine("  Видалення скасовано.");
            continue;
        }

        // Крок 4: DELETE
        var totalBefore = db.Records.Count();

        var toDelete = query.ToList();        // завантажуємо записи, що підпадають під умову
        db.Records.RemoveRange(toDelete);     // позначаємо їх на видалення
        db.SaveChanges();                     // один виклик - одна транзакція

        // Перевірка результату
        var totalAfter = db.Records.Count();
        var stillMatching = query.Count();    // той самий query виконується знову, вже по новому стану бази

        Console.WriteLine($"\n  Видалено показів: {totalBefore - totalAfter}.");
        Console.WriteLine($"  Усього показів у базі: було {totalBefore}, стало {totalAfter}.");
        Console.WriteLine($"  Показів, що ще підпадають під умову: {stillMatching}.");
    }
}

// ===================== Крок 10: автонаповнення =====================
static void SeedFiveSensors(AppDbContext db)
{
    Console.WriteLine("\n=== Наповнення бази ===");

    for (var i = 1; i <= SensorCount; i++)
    {
        var name = $"sensor-{i:D2}";

        // Не створюємо дублікат, якщо програму запускають повторно
        if (db.Devices.Any(d => d.Name == name))
        {
            Console.WriteLine($"  '{name}' уже є в базі, пропускаємо.");
            continue;
        }

        DeviceSeeder.SeedDevice(db, name, ReadingCount, MinValue, MaxValue);

        // Фактичну кількість беремо з бази: генератор сам відсіює частину показів
        var saved = db.Records.Count(r => r.Device.Name == name);
        Console.WriteLine($"  '{name}': згенеровано {ReadingCount}, збережено {saved}");
    }
}

// ===================== Крок 10: індивідуальний запит (варіант 3) =====================
// Для фази, яку вводить користувач: найраніший і найпізніший показ
// та кількість показів поза діапазоном 210-230 В
static void PhaseQuery(AppDbContext db)
{
    while (true)
    {
        Console.Write("\nВведіть фазу (1, 2 або 3; порожній рядок - назад у меню): ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
        {
            break;
        }

        if (!int.TryParse(input, out var phase))
        {
            Console.WriteLine("  Потрібно ввести число.");
            continue;
        }

        // Лише опис запиту (відкладене виконання)
        var phaseRecords = db.Records.Where(r => r.Phase == phase);

        var total = phaseRecords.Count();
        if (total == 0)
        {
            Console.WriteLine($"  Немає даних для фази {phase}.");
            continue;
        }

        var earliest = phaseRecords.OrderBy(r => r.Timestamp).FirstOrDefault();
        var latest = phaseRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault();
        var outside = phaseRecords.Count(r => r.Value < LowLimit || r.Value > HighLimit);

        Console.WriteLine($"\n=== Фаза {phase}: покази напруги ===");
        Console.WriteLine($"  Усього показів: {total}");

        if (earliest is not null)
        {
            Console.WriteLine($"  Найраніший показ: {earliest.Timestamp:yyyy-MM-dd HH:mm:ss}, {earliest.Value:F2} В");
        }

        if (latest is not null)
        {
            Console.WriteLine($"  Найпізніший показ: {latest.Timestamp:yyyy-MM-dd HH:mm:ss}, {latest.Value:F2} В");
        }

        Console.WriteLine($"  Поза діапазоном {LowLimit}-{HighLimit} В: {outside} з {total}");
    }
}

// ===================== Допоміжні методи введення =====================
static bool TryReadDouble(string prompt, out double value)
{
    Console.Write(prompt);
    // Приймаємо і крапку, і кому як десятковий роздільник
    var text = Console.ReadLine()?.Trim().Replace(',', '.');

    if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
    {
        Console.WriteLine("  Потрібно ввести число (наприклад, 25.5).");
        return false;
    }

    return true;
}

static bool TryReadDate(string prompt, out DateTime value)
{
    Console.Write(prompt);
    var text = Console.ReadLine()?.Trim();

    string[] formats = { "yyyy-MM-dd HH:mm", "yyyy-MM-dd" };
    if (!DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
    {
        Console.WriteLine("  Невірний формат дати. Приклад: 2026-10-19 14:30");
        return false;
    }

    return true;
}
