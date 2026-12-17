// Data/ITelemetryRepository.cs
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Contract for asynchronous access to devices and telemetry records.
/// The code that uses the repository depends on this interface, not on EF Core.
/// </summary>
public interface ITelemetryRepository
{
    /// <summary>
    /// Creates a new device and saves it to the database.
    /// </summary>
    /// <param name="name">The name of the new device.</param>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>The saved device with its generated Id.</returns>
    Task<Device> AddDeviceAsync(string name, CancellationToken ct = default);

    /// <summary>
    /// Saves telemetry readings and attaches them to the specified device.
    /// </summary>
    /// <param name="deviceId">Identifier of the device the readings belong to.</param>
    /// <param name="readings">The readings to save.</param>
    /// <param name="ct">Token that cancels the operation.</param>
    Task AddReadingsAsync(int deviceId, IEnumerable<TelemetryRecord> readings, CancellationToken ct = default);

    /// <summary>
    /// Returns all devices ordered by Id, without their records.
    /// </summary>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>The list of devices.</returns>
    Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default);

    /// <summary>
    /// Returns a device together with all its records (Include, one SQL command).
    /// </summary>
    /// <param name="id">Identifier of the device.</param>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>The device with records, or null if it does not exist.</returns>
    Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Returns id, name and records count of every device with a single SQL command (projection).
    /// </summary>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>The list of device summaries ordered by Id.</returns>
    Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default);

    /// <summary>
    /// Renames a device.
    /// </summary>
    /// <param name="id">Identifier of the device.</param>
    /// <param name="newName">The new name.</param>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>True if the device was found and renamed; otherwise false.</returns>
    Task<bool> RenameDeviceAsync(int id, string newName, CancellationToken ct = default);

    /// <summary>
    /// Deletes a device; its records are deleted by cascade.
    /// </summary>
    /// <param name="id">Identifier of the device.</param>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>True if the device was found and deleted; otherwise false.</returns>
    Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default);

    // ---- Варіант 3 ----

    /// <summary>
    /// Task A (from Lab 3): statistics of the readings of one phase - total count, the earliest
    /// and the latest reading, and the number of readings outside the range [lowLimit; highLimit].
    /// </summary>
    /// <param name="phase">The phase (1, 2 or 3).</param>
    /// <param name="lowLimit">Lower bound of the allowed range.</param>
    /// <param name="highLimit">Upper bound of the allowed range.</param>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>The statistics; for a phase without readings the counts are 0 and Earliest/Latest are null.</returns>
    Task<PhaseStatistics> GetPhaseStatisticsAsync(
        int phase, double lowLimit, double highLimit, CancellationToken ct = default);

    /// <summary>
    /// Task B: a device with its N newest readings of the specified phase
    /// (Include + Where + OrderByDescending + Take, one SQL command).
    /// </summary>
    /// <param name="deviceId">Identifier of the device.</param>
    /// <param name="phase">The phase (1, 2 or 3).</param>
    /// <param name="count">How many newest readings to return (must be positive).</param>
    /// <param name="ct">Token that cancels the operation.</param>
    /// <returns>The device with at most <paramref name="count"/> records (newest first), or null if the device does not exist.</returns>
    Task<Device?> GetDeviceWithLatestPhaseRecordsAsync(
        int deviceId, int phase, int count, CancellationToken ct = default);

    // ---- Lab 5: Web API ----

    /// <summary>Checks whether a device exists.</summary>
    Task<bool> DeviceExistsAsync(int id, CancellationToken ct = default);

    /// <summary>Checks whether the name is taken (optionally ignoring one device).</summary>
    Task<bool> DeviceNameExistsAsync(string name, int? exceptId = null, CancellationToken ct = default);

    /// <summary>Returns the summary of one device, or null.</summary>
    Task<DeviceSummary?> GetSummaryAsync(int id, CancellationToken ct = default);

    /// <summary>Returns the newest readings of a device.</summary>
    Task<List<TelemetryRecord>> GetReadingsAsync(int deviceId, int take, CancellationToken ct = default);

    /// <summary>Returns one reading of a device, or null.</summary>
    Task<TelemetryRecord?> GetReadingAsync(int deviceId, int readingId, CancellationToken ct = default);

    /// <summary>Saves a new reading and returns it with the generated Id.</summary>
    Task<TelemetryRecord> AddReadingAsync(int deviceId, double value, DateTime timestamp,
        CancellationToken ct = default);
}
