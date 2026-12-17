using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace IoTTelemetryLab.Controllers;

/// <summary>HTTP endpoints for statistics.</summary>
[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly ITelemetryRepository _repository;
    private readonly TelemetrySettings _settings;

    /// <summary>Creates the controller.</summary>
    public StatsController(ITelemetryRepository repository, IOptions<TelemetrySettings> settings)
    {
        _repository = repository;
        _settings = settings.Value;
    }

    /// <summary>Returns statistics of one phase using the limits from the settings.</summary>
    // Варіант 3, А: GET api/stats/phases/1
    [HttpGet("phases/{phase:int:range(1,3)}")]
    public async Task<ActionResult<PhaseStatsResponse>> GetPhase(int phase, CancellationToken ct)
    {
        var stats = await _repository.GetPhaseStatisticsAsync(
            phase, _settings.LowLimit, _settings.HighLimit, ct);

        return new PhaseStatsResponse(
            stats.Phase, stats.TotalCount,
            ToResponse(stats.Earliest), ToResponse(stats.Latest),
            stats.OutsideRangeCount);
    }

    /// <summary>Maps the entity to the API contract; null stays null.</summary>
    private static ReadingResponse? ToResponse(TelemetryRecord? r)
        => r is null ? null : new(r.Id, r.DeviceId, r.Value, r.Timestamp);
}
