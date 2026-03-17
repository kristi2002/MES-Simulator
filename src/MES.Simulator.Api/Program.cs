using Microsoft.EntityFrameworkCore;
using MES.Simulator.Api.Hubs;
using MES.Simulator.Api.Services;
using MES.Simulator.Application.Interfaces;
using MES.Simulator.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ITelemetryBroadcaster, SignalRTelemetryBroadcaster>();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MES.Simulator.Infrastructure.Data.MesDbContext>();
    db.Database.Migrate();
}

app.UseCors();
if (!app.Environment.IsDevelopment() || app.Configuration["ASPNETCORE_URLS"]?.Contains("https") == true)
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.MapHub<TelemetryHub>("/hubs/telemetry");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();
