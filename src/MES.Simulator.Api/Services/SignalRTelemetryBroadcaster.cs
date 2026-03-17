using Microsoft.AspNetCore.SignalR;
using MES.Simulator.Application.Interfaces;
using MES.Simulator.Application.ViewModels;
using MES.Simulator.Api.Hubs;

namespace MES.Simulator.Api.Services;

public class SignalRTelemetryBroadcaster : ITelemetryBroadcaster
{
    private readonly IHubContext<TelemetryHub> _hubContext;

    public SignalRTelemetryBroadcaster(IHubContext<TelemetryHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task BroadcastAsync(TelemetryViewModel reading, CancellationToken cancellationToken = default)
    {
        return _hubContext.Clients.All.SendAsync("ReceiveTelemetry", reading, cancellationToken);
    }
}
