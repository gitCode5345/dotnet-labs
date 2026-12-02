// Data/AppDbContext.cs
using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Context class for the application,
/// representing the database session and providing access to the Device and TelemetryRecord entities.
/// Provider, connection string and logging are configured in the DI registration (Program.cs).
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Creates the context with options supplied from outside (by the DI container).
    /// </summary>
    /// <param name="options">The options to configure the context.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Devices table.</summary>
    public DbSet<Device> Devices => Set<Device>();

    /// <summary>Telemetry records table.</summary>
    public DbSet<TelemetryRecord> Records => Set<TelemetryRecord>();

    /// <summary>
    /// Configures the model that was discovered by convention from the entity types
    /// exposed in DbSet properties on the derived context. The resulting model may be cached
    /// and re-used for subsequent instances of the derived context.
    /// </summary>
    /// <param name="modelBuilder">The builder being used to construct the model for the context.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>()
            .Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<TelemetryRecord>()
            .HasOne(r => r.Device)
            .WithMany(d => d.Records)
            .HasForeignKey(r => r.DeviceId);
    }
}
