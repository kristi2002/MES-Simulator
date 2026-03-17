using Microsoft.EntityFrameworkCore;
using MES.Simulator.Domain.Entities;

namespace MES.Simulator.Infrastructure.Data;

public class MesDbContext : DbContext
{
    public MesDbContext(DbContextOptions<MesDbContext> options) : base(options) { }

    public DbSet<TelemetryReading> TelemetryReadings => Set<TelemetryReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TelemetryReading>(e =>
        {
            e.ToTable("TelemetryReadings");
            e.HasKey(x => x.Id);
            e.Property(x => x.MachineId).HasMaxLength(50).IsRequired();
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            e.HasIndex(x => new { x.MachineId, x.Timestamp });
        });
    }
}
