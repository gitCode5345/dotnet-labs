using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

/// <summary>HTTP endpoints for devices.</summary>
[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly ITelemetryRepository _repository;

    /// <summary>Creates the controller.</summary>
    public DevicesController(ITelemetryRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Returns all devices with their record counts.</summary>
    // GET api/devices
    [HttpGet]
    public async Task<ActionResult<List<DeviceSummary>>> GetAll(CancellationToken ct)
        => await _repository.GetSummariesAsync(ct);

    /// <summary>Returns one device, or 404.</summary>
    // GET api/devices/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceSummary>> GetById(int id, CancellationToken ct)
    {
        var summary = await _repository.GetSummaryAsync(id, ct);
        if (summary is null) return NotFound();
        return summary;
    }

    /// <summary>Creates a device: 201, 400 or 409.</summary>
    // POST api/devices   тіло: { "name": "sensor-21" }
    [HttpPost]
    public async Task<ActionResult<DeviceSummary>> Create(DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("Назва пристрою не може бути порожньою.");
        }

        if (await _repository.DeviceNameExistsAsync(name, ct: ct))
        {
            return Conflict($"Пристрій '{name}' уже існує.");
        }

        var device = await _repository.AddDeviceAsync(name, ct);
        var response = new DeviceSummary(device.Id, device.Name, 0);

        // 201 Created + заголовок Location: /api/devices/{id}
        return CreatedAtAction(nameof(GetById), new { id = device.Id }, response);
    }

    /// <summary>Renames a device: 204, 400, 404 or 409.</summary>
    // PUT api/devices/5   тіло: { "name": "new-name" }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Rename(int id, DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("Назва пристрою не може бути порожньою.");
        }

        if (await _repository.DeviceNameExistsAsync(name, id, ct))
        {
            return Conflict($"Пристрій '{name}' уже існує.");
        }

        var found = await _repository.RenameDeviceAsync(id, name, ct);
        if (!found) return NotFound();
        return NoContent();
    }

    /// <summary>Deletes a device and its readings: 204 or 404.</summary>
    // DELETE api/devices/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _repository.DeleteDeviceAsync(id, ct);
        if (!deleted) return NotFound();
        return NoContent();   // покази видаляються каскадом (ЛР3)
    }
}
