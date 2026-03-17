namespace MES.Simulator.Application.DTOs;

/// <summary>
/// Data Transfer Object - represents telemetry data "as it is" from the source.
/// Keeps UI logic separate from database logic.
/// </summary>
public record TelemetryDto
{
    public string MachineId { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public double Temperature { get; init; }
    public double Pressure { get; init; }
    public double Vibration { get; init; }
    public double Speed { get; init; }
    public string Status { get; init; } = string.Empty;
}
