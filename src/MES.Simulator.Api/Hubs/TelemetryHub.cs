using Microsoft.AspNetCore.SignalR;

namespace MES.Simulator.Api.Hubs;

public class TelemetryHub : Hub
{
    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }
}
