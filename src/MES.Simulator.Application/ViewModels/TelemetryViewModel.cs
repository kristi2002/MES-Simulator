namespace MES.Simulator.Application.ViewModels;

/// <summary>
/// ViewModel - represents data "as the user needs to see it" in the dashboard.
/// Keeps UI logic separate from database logic.
/// </summary>
public record TelemetryViewModel
{
    public string MachineId { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public string FormattedTimestamp => Timestamp.ToString("HH:mm:ss.fff");
    public double Temperature { get; init; }
    public double Pressure { get; init; }
    public double Vibration { get; init; }
    public double Speed { get; init; }
    public string Status { get; init; } = string.Empty;
    public string StatusColor => Status.ToUpperInvariant() switch
    {
        "RUNNING" => "green",
        "WARNING" => "orange",
        "ERROR" => "red",
        "IDLE" => "gray",
        _ => "blue"
    };
}
