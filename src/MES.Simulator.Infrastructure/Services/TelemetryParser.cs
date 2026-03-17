using System.Text;
using System.Text.Json;
using MES.Simulator.Application.DTOs;

namespace MES.Simulator.Infrastructure.Services;

/// <summary>
/// Parses raw TCP payloads from machine simulator into TelemetryDto.
/// Expected JSON format: {"MachineId":"M1","Timestamp":"...","Temperature":...,"Pressure":...,"Vibration":...,"Speed":...,"Status":"..."}
/// </summary>
public static class TelemetryParser
{
    public static TelemetryDto? TryParse(byte[] rawData)
    {
        try
        {
            var json = Encoding.UTF8.GetString(rawData);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            return new TelemetryDto
            {
                MachineId = root.GetProperty("MachineId").GetString() ?? "unknown",
                Timestamp = root.TryGetProperty("Timestamp", out var ts)
                    ? DateTime.TryParse(ts.GetString(), out var dt) ? dt : DateTime.UtcNow
                    : DateTime.UtcNow,
                Temperature = root.TryGetProperty("Temperature", out var t) ? t.GetDouble() : 0,
                Pressure = root.TryGetProperty("Pressure", out var p) ? p.GetDouble() : 0,
                Vibration = root.TryGetProperty("Vibration", out var v) ? v.GetDouble() : 0,
                Speed = root.TryGetProperty("Speed", out var s) ? s.GetDouble() : 0,
                Status = root.GetProperty("Status").GetString() ?? "UNKNOWN"
            };
        }
        catch
        {
            return null;
        }
    }
}
