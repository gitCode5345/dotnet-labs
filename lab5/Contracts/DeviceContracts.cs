// Contracts/DeviceContracts.cs
namespace IoTTelemetryLab.Contracts;

/// <summary>Request body for creating or renaming a device.</summary>
public record DeviceNameRequest(string Name);
