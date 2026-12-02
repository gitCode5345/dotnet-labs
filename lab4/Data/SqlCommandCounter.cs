// Data/SqlCommandCounter.cs
namespace IoTTelemetryLab.Data;

/// <summary>
/// Diagnostic helper that counts the SQL commands executed by EF Core.
/// It is connected to the context through LogTo and is used to prove that a query
/// is executed with a single SQL command (N+1 problem, projection, Include).
/// </summary>
public static class SqlCommandCounter
{
    /// <summary>
    /// Number of SQL commands executed since the last <see cref="Reset"/>.
    /// </summary>
    public static int Count { get; private set; }

    /// <summary>
    /// Sets the counter back to zero. Call it before the code that is being measured.
    /// </summary>
    public static void Reset() => Count = 0;

    /// <summary>
    /// Log handler for EF Core: increments the counter for every "Executed DbCommand" message.
    /// </summary>
    /// <param name="message">The text of the EF Core log message.</param>
    public static void OnLog(string message)
    {
        if (message.Contains("Executed DbCommand"))
        {
            Count++;
        }
    }
}
