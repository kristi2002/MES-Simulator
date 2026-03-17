using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MES.Simulator.Application.Interfaces;
using MES.Simulator.Domain.Interfaces;
using MES.Simulator.Infrastructure.Data;
using MES.Simulator.Infrastructure.Repositories;
using MES.Simulator.Infrastructure.Services;
using MES.Simulator.Infrastructure.Services.Implementation;

namespace MES.Simulator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MesDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection") ?? 
                "Server=(localdb)\\mssqllocaldb;Database=MES_Simulator;Trusted_Connection=True;MultipleActiveResultSets=true"));

        services.AddScoped<ITelemetryRepository, TelemetryRepository>();
        services.AddSingleton<BufferedTelemetryWriter>();
        services.AddScoped<ITelemetryIngestionService, TelemetryIngestionService>();

        services.Configure<TcpOptions>(configuration.GetSection(TcpOptions.Section));

        services.AddHostedService<TcpIngestionBackgroundService>();

        return services;
    }
}
