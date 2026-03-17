namespace MES.Simulator.Application.Interfaces;

/// <summary>
/// Service responsible for ingesting telemetry data and persisting it.
/// Coordinates between TCP listener, buffering, and database.
/// </summary>
public interface ITelemetryIngestionService
{
    Task ProcessReadingAsync(byte[] rawData, CancellationToken cancellationToken = default);
}
