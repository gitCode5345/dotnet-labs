// Data/TelemetryRepository.cs
using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

/// <summary>
/// EF Core implementation of <see cref="ITelemetryRepository"/> on top of <see cref="AppDbContext"/>.
/// Read-only queries use AsNoTracking, methods that modify entities read them with tracking,
/// and aggregates are calculated in SQL via projection.
/// </summary>
public class TelemetryRepository : ITelemetryRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Creates the repository; the context is supplied by the DI container.
    /// </summary>
    /// <param name="context">The database context.</param>
    public TelemetryRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Device> AddDeviceAsync(string name, CancellationToken ct = default)
    {
        var device = new Device { Name = name };
        _context.Devices.Add(device);
        await _context.SaveChangesAsync(ct);
        return device;
    }

    /// <inheritdoc />
    public async Task AddReadingsAsync(int deviceId, IEnumerable<TelemetryRecord> readings,
        CancellationToken ct = default)
    {
        // ToList() фіксує колекцію: ледачий LINQ-запит при другому переборі створив би нові об'єкти
        var list = readings.ToList();
        foreach (var r in list)
        {
            r.DeviceId = deviceId;
        }

        _context.Records.AddRange(list);
        await _context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default)
        => await _context.Devices
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default)
        => await _context.Devices
            .Include(d => d.Records)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    /// <inheritdoc />
    public async Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default)
        => await _context.Devices
            .OrderBy(d => d.Id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<bool> RenameDeviceAsync(int id, string newName, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct); // з відстеженням
        if (device is null) return false;

        device.Name = newName;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null) return false;

        _context.Devices.Remove(device); // покази видаляються каскадом (ЛР3)
        await _context.SaveChangesAsync(ct);
        return true;
    }

    // ===================== Варіант 3, завдання А =====================
    /// <inheritdoc />
    public async Task<PhaseStatistics> GetPhaseStatisticsAsync(
        int phase, double lowLimit, double highLimit, CancellationToken ct = default)
    {
        // Лише опис запиту (відкладене виконання); сутності читаються без відстеження
        var phaseRecords = _context.Records
            .AsNoTracking()
            .Where(r => r.Phase == phase);

        var total = await phaseRecords.CountAsync(ct);
        if (total == 0)
        {
            // Порожня вибірка - не виняток
            return new PhaseStatistics(phase, 0, null, null, 0);
        }

        var earliest = await phaseRecords.OrderBy(r => r.Timestamp).FirstOrDefaultAsync(ct);
        var latest = await phaseRecords.OrderByDescending(r => r.Timestamp).FirstOrDefaultAsync(ct);
        var outside = await phaseRecords.CountAsync(r => r.Value < lowLimit || r.Value > highLimit, ct);

        return new PhaseStatistics(phase, total, earliest, latest, outside);
    }

    // ===================== Варіант 3, завдання Б =====================
    /// <inheritdoc />
    public async Task<Device?> GetDeviceWithLatestPhaseRecordsAsync(
        int deviceId, int phase, int count, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        // Filtered Include: Where + OrderByDescending + Take виконуються всередині одного SQL-запиту.
        // Якщо у фази немає показів - Records буде порожнім, виняток не виникає.
        return await _context.Devices
            .AsNoTracking()
            .Include(d => d.Records
                .Where(r => r.Phase == phase)
                .OrderByDescending(r => r.Timestamp)
                .Take(count))
            .FirstOrDefaultAsync(d => d.Id == deviceId, ct);
    }

    // ===================== ЛР5: методи для Web API =====================
    /// <inheritdoc />
    public async Task<bool> DeviceExistsAsync(int id, CancellationToken ct = default)
        => await _context.Devices.AnyAsync(d => d.Id == id, ct);

    /// <inheritdoc />
    public async Task<bool> DeviceNameExistsAsync(string name, int? exceptId = null,
        CancellationToken ct = default)
    {
        var query = _context.Devices.Where(d => d.Name == name);
        if (exceptId is not null)
        {
            query = query.Where(d => d.Id != exceptId.Value); // не вважати конфліктом сам пристрій
        }

        return await query.AnyAsync(ct);
    }

    /// <inheritdoc />
    public async Task<DeviceSummary?> GetSummaryAsync(int id, CancellationToken ct = default)
        => await _context.Devices
            .Where(d => d.Id == id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .FirstOrDefaultAsync(ct);

    /// <inheritdoc />
    public async Task<List<TelemetryRecord>> GetReadingsAsync(int deviceId, int take,
        CancellationToken ct = default)
        => await _context.Records
            .AsNoTracking()
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.Timestamp)
            .Take(take)
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<TelemetryRecord?> GetReadingAsync(int deviceId, int readingId,
        CancellationToken ct = default)
        => await _context.Records
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.DeviceId == deviceId && r.Id == readingId, ct);

    /// <inheritdoc />
    public async Task<TelemetryRecord> AddReadingAsync(int deviceId, double value, DateTime timestamp,
        CancellationToken ct = default)
    {
        var record = new TelemetryRecord { DeviceId = deviceId, Value = value, Timestamp = timestamp };
        _context.Records.Add(record);
        await _context.SaveChangesAsync(ct); // після збереження record.Id заповнено
        return record;
    }
}
