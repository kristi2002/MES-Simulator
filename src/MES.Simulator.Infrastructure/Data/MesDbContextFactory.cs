using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MES.Simulator.Infrastructure.Data;

/// <summary>
/// Used by EF Core tools at design time (e.g. migrations) when the startup project's DI cannot be used.
/// </summary>
public class MesDbContextFactory : IDesignTimeDbContextFactory<MesDbContext>
{
    public MesDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MesDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=KRISTI;Database=MES_Simulator;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");

        return new MesDbContext(optionsBuilder.Options);
    }
}
