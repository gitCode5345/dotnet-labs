using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

/// <summary>HTTP endpoints for the readings of a device.</summary>
[ApiController]
[Route("api/devices/{deviceId:int}/readings")]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryRepository _repository;

    /// <summary>Creates the controller.</summary>
    public TelemetryController(ITelemetryRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Returns the newest readings of a device, or 404.</summary>
    // GET api/devices/1/readings?take=20
    [HttpGet]
    public async Task<ActionResult<List<ReadingResponse>>> GetAll(
        int deviceId, int take = 50, CancellationToken ct = default)
    {
        if (!await _repository.DeviceExistsAsync(deviceId, ct)) return NotFound();

        take = Math.Clamp(take, 1, 500);   // тимчасове обмеження; повноцінна валідація - ЛР6
        var records = await _repository.GetReadingsAsync(deviceId, take, ct);
        return records.Select(ToResponse).ToList();
    }

    /// <summary>Returns one reading of a device, or 404.</summary>
    // GET api/devices/1/readings/42
    [HttpGet("{readingId:int}")]
    public async Task<ActionResult<ReadingResponse>> GetById(
        int deviceId, int readingId, CancellationToken ct)
    {
        var record = await _repository.GetReadingAsync(deviceId, readingId, ct);
        if (record is null) return NotFound();
        return ToResponse(record);
    }

    /// <summary>Adds a reading to a device: 201 or 404.</summary>
    // POST api/devices/1/readings      тіло: { "value": 225.5 }
    [HttpPost]
    public async Task<ActionResult<ReadingResponse>> Create(
        int deviceId, CreateReadingRequest request, CancellationToken ct)
    {
        if (!await _repository.DeviceExistsAsync(deviceId, ct)) return NotFound();

        var timestamp = request.Timestamp ?? DateTime.UtcNow;
        var record = await _repository.AddReadingAsync(deviceId, request.Value, timestamp, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { deviceId, readingId = record.Id },
            ToResponse(record));
    }

    /// <summary>Returns the newest readings of one phase, or 404 if the device does not exist.</summary>
    // Варіант 3, Б: GET api/devices/1/readings/byphase/2?take=10
    [HttpGet("byphase/{phase:int:range(1,3)}")]
    public async Task<ActionResult<PhaseReadingsResponse>> GetByPhase(
        int deviceId, int phase, int take = 10, CancellationToken ct = default)
    {
        take = Math.Clamp(take, 1, 500);
        var device = await _repository.GetDeviceWithLatestPhaseRecordsAsync(deviceId, phase, take, ct);
        if (device is null) return NotFound();   // пристрою немає

        // Порожній список - не помилка: пристрій є, але показів цієї фази немає
        var readings = device.Records.Select(ToResponse).ToList();
        return new PhaseReadingsResponse(device.Id, device.Name, phase, readings.Count, readings);
    }

    /// <summary>Maps the entity to the API contract.</summary>
    // Відображення сутності на зовнішній контракт
    private static ReadingResponse ToResponse(TelemetryRecord r)
        => new(r.Id, r.DeviceId, r.Value, r.Timestamp);
}
