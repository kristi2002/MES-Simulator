using MES.Simulator.Domain.Entities;

namespace MES.Simulator.Domain.Interfaces;

/// <summary>
/// Repository interface for telemetry data persistence.
/// Define interfaces first to enable dependency injection.
/// </summary>
public interface ITelemetryRepository
{
    Task AddAsync(TelemetryReading reading, CancellationToken cancellationToken = default);
    Task AddBatchAsync(IEnumerable<TelemetryReading> readings, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TelemetryReading>> GetRecentAsync(string machineId, int count, CancellationToken cancellationToken = default);
    Task<bool> IsConnectionHealthyAsync(CancellationToken cancellationToken = default);
}
