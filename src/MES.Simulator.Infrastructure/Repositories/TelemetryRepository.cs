using Microsoft.EntityFrameworkCore;
using MES.Simulator.Domain.Entities;
using MES.Simulator.Domain.Interfaces;
using MES.Simulator.Infrastructure.Data;

namespace MES.Simulator.Infrastructure.Repositories;

public class TelemetryRepository : ITelemetryRepository
{
    private readonly MesDbContext _db;
    private static readonly SemaphoreSlim _writeLock = new(1, 1);

    public TelemetryRepository(MesDbContext db) => _db = db;

    public async Task AddAsync(TelemetryReading reading, CancellationToken cancellationToken = default)
    {
        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            _db.TelemetryReadings.Add(reading);
            await _db.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task AddBatchAsync(IEnumerable<TelemetryReading> readings, CancellationToken cancellationToken = default)
    {
        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            _db.TelemetryReadings.AddRange(readings);
            await _db.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task<IReadOnlyList<TelemetryReading>> GetRecentAsync(string machineId, int count, CancellationToken cancellationToken = default)
    {
        return await _db.TelemetryReadings
            .Where(x => x.MachineId == machineId)
            .OrderByDescending(x => x.Timestamp)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsConnectionHealthyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _db.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            return false;
        }
    }
}
