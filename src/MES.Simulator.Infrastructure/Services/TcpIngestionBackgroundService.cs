using System.Net;
using System.Net.Sockets;
using MES.Simulator.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MES.Simulator.Infrastructure.Services;

public class TcpIngestionBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TcpIngestionBackgroundService> _logger;
    private readonly TcpOptions _options;

    public TcpIngestionBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<TcpOptions> options,
        ILogger<TcpIngestionBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var listener = new TcpListener(IPAddress.Any, _options.Port);
        listener.Start();
        _logger.LogInformation("TCP listener started on port {Port}", _options.Port);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var client = await listener.AcceptTcpClientAsync(stoppingToken);
                _ = Task.Run(() => HandleClientAsync(client, stoppingToken), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error accepting TCP connection");
            }
        }

        listener.Stop();
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken stoppingToken)
    {
        using (client)
        using (var stream = client.GetStream())
        using (var scope = _scopeFactory.CreateScope())
        {
            var ingestionService = scope.ServiceProvider.GetRequiredService<ITelemetryIngestionService>();
            var buffer = new byte[4096];
            var messageBuffer = new List<byte>();

            try
            {
                while (!stoppingToken.IsCancellationRequested && client.Connected)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), stoppingToken);
                    if (read == 0) break;

                    for (var i = 0; i < read; i++)
                    {
                        if (buffer[i] == '\n' || buffer[i] == '\r')
                        {
                            if (messageBuffer.Count > 0)
                            {
                                var payload = messageBuffer.ToArray();
                                messageBuffer.Clear();
                                await ingestionService.ProcessReadingAsync(payload, stoppingToken);
                            }
                        }
                        else
                        {
                            messageBuffer.Add(buffer[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "TCP client disconnected");
            }
        }
    }
}

public class TcpOptions
{
    public const string Section = "Tcp";
    public int Port { get; set; } = 5555;
}
