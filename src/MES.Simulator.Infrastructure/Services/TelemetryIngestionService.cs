using MES.Simulator.Application.Interfaces;
using MES.Simulator.Infrastructure.Services;
using Microsoft.Extensions.Logging;

namespace MES.Simulator.Infrastructure.Services.Implementation;

public class TelemetryIngestionService : ITelemetryIngestionService
{
    private readonly BufferedTelemetryWriter _writer;
    private readonly ILogger<TelemetryIngestionService> _logger;

    public TelemetryIngestionService(
        BufferedTelemetryWriter writer,
        ILogger<TelemetryIngestionService> logger)
    {
        _writer = writer;
        _logger = logger;
    }

    public async Task ProcessReadingAsync(byte[] rawData, CancellationToken cancellationToken = default)
    {
        var dto = TelemetryParser.TryParse(rawData);
        if (dto == null)
        {
            _logger.LogWarning("Failed to parse telemetry payload");
            return;
        }

        await _writer.WriteAsync(dto, cancellationToken);
    }
}
