using MES.Simulator.Application.ViewModels;

namespace MES.Simulator.Application.Interfaces;

/// <summary>
/// Interface for broadcasting telemetry to connected SignalR clients.
/// </summary>
public interface ITelemetryBroadcaster
{
    Task BroadcastAsync(TelemetryViewModel reading, CancellationToken cancellationToken = default);
}
