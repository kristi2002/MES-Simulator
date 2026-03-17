using Microsoft.AspNetCore.SignalR.Client;
using MES.Simulator.Application.ViewModels;

namespace MES.Simulator.Blazor.Services;

public class TelemetryHubService : IAsyncDisposable
{
    private HubConnection? _connection;

    public event Action<TelemetryViewModel>? OnTelemetryReceived;

    public async Task ConnectAsync(string apiBaseUrl, CancellationToken cancellationToken = default)
    {
        var hubUrl = apiBaseUrl.TrimEnd('/') + "/hubs/telemetry";

        _connection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .WithAutomaticReconnect()
            .Build();

        _connection.On<TelemetryViewModel>("ReceiveTelemetry", vm => OnTelemetryReceived?.Invoke(vm));

        await _connection.StartAsync(cancellationToken);
    }

    public bool IsConnected => _connection?.State == HubConnectionState.Connected;

    public async ValueTask DisposeAsync()
    {
        if (_connection != null)
        {
            await _connection.DisposeAsync();
        }
    }
}
