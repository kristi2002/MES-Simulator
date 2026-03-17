namespace MES.Simulator.Domain.Entities;

/// <summary>
/// Represents a single telemetry reading from a machine simulator.
/// </summary>
public class TelemetryReading
{
    public long Id { get; set; }
    public string MachineId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public double Temperature { get; set; }
    public double Pressure { get; set; }
    public double Vibration { get; set; }
    public double Speed { get; set; }
    public string Status { get; set; } = string.Empty;
}
