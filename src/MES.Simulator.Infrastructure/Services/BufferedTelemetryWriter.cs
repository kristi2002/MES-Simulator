using System.Collections.Concurrent;
using MES.Simulator.Application.DTOs;
using MES.Simulator.Domain.Entities;
using MES.Simulator.Domain.Interfaces;
using MES.Simulator.Application.Mapping;
using MES.Simulator.Application.Interfaces;
using MES.Simulator.Application.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MES.Simulator.Infrastructure.Services;

/// <summary>
/// Buffers telemetry when database connection drops.
/// Flushes buffered data when connection is restored.
/// </summary>
public class BufferedTelemetryWriter
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ITelemetryBroadcaster _broadcaster;
    private readonly ILogger<BufferedTelemetryWriter> _logger;
    private readonly ConcurrentQueue<TelemetryDto> _buffer = new();
    private readonly int _maxBufferSize = 10_000;
    private volatile bool _lastDbCheckWasHealthy = true;

    public BufferedTelemetryWriter(
        IServiceScopeFactory scopeFactory,
        ITelemetryBroadcaster broadcaster,
        ILogger<BufferedTelemetryWriter> logger)
    {
        _scopeFactory = scopeFactory;
        _broadcaster = broadcaster;
        _logger = logger;
    }

    public int BufferedCount => _buffer.Count;

    public async Task WriteAsync(TelemetryDto dto, CancellationToken cancellationToken = default)
    {
        // Always broadcast in real-time (SignalR doesn't need DB)
        await _broadcaster.BroadcastAsync(dto.ToViewModel(), cancellationToken);

        await using var scope = _scopeFactory.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<ITelemetryRepository>();

        // Try to persist
        var healthy = await repository.IsConnectionHealthyAsync(cancellationToken);
        if (!healthy)
        {
            _lastDbCheckWasHealthy = false;
            Enqueue(dto);
            return;
        }

        // DB is healthy - flush buffer first if we had buffered data
        if (!_lastDbCheckWasHealthy)
        {
            await FlushBufferAsync(cancellationToken);
            _lastDbCheckWasHealthy = true;
        }

        try
        {
            var entity = dto.ToEntity();
            await repository.AddAsync(entity, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Database write failed, buffering reading");
            _lastDbCheckWasHealthy = false;
            Enqueue(dto);
        }
    }

    private void Enqueue(TelemetryDto dto)
    {
        if (_buffer.Count >= _maxBufferSize)
        {
            _logger.LogWarning("Buffer full, dropping oldest reading");
            _buffer.TryDequeue(out _);
        }
        _buffer.Enqueue(dto);
    }

    public async Task FlushBufferAsync(CancellationToken cancellationToken = default)
    {
        var toFlush = new List<TelemetryDto>();
        while (_buffer.TryDequeue(out var dto))
            toFlush.Add(dto);

        if (toFlush.Count == 0) return;

        var entities = toFlush.Select(x => x.ToEntity()).ToList();
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<ITelemetryRepository>();
            await repository.AddBatchAsync(entities, cancellationToken);
            _logger.LogInformation("Flushed {Count} buffered readings to database", toFlush.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to flush buffer");
            foreach (var d in toFlush)
                _buffer.Enqueue(d);
        }
    }
}
