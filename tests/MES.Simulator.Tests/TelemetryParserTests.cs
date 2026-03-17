using System.Text;
using MES.Simulator.Infrastructure.Services;
using Xunit;

namespace MES.Simulator.Tests;

public class TelemetryParserTests
{
    [Fact]
    public void TryParse_ValidJson_ReturnsTelemetryDto()
    {
        var json = """{"MachineId":"M1","Timestamp":"2025-03-17T12:00:00Z","Temperature":45.5,"Pressure":2.3,"Vibration":0.1,"Speed":500,"Status":"RUNNING"}""";
        var bytes = Encoding.UTF8.GetBytes(json);

        var result = TelemetryParser.TryParse(bytes);

        Assert.NotNull(result);
        Assert.Equal("M1", result.MachineId);
        Assert.Equal(45.5, result.Temperature);
        Assert.Equal(2.3, result.Pressure);
        Assert.Equal(0.1, result.Vibration);
        Assert.Equal(500, result.Speed);
        Assert.Equal("RUNNING", result.Status);
    }

    [Fact]
    public void TryParse_InvalidJson_ReturnsNull()
    {
        var bytes = Encoding.UTF8.GetBytes("not valid json");

        var result = TelemetryParser.TryParse(bytes);

        Assert.Null(result);
    }

    [Fact]
    public void TryParse_MissingOptionalFields_UsesDefaults()
    {
        var json = """{"MachineId":"M2","Status":"IDLE"}""";
        var bytes = Encoding.UTF8.GetBytes(json);

        var result = TelemetryParser.TryParse(bytes);

        Assert.NotNull(result);
        Assert.Equal("M2", result.MachineId);
        Assert.Equal("IDLE", result.Status);
        Assert.Equal(0, result.Temperature);
        Assert.Equal(0, result.Pressure);
    }

    [Fact]
    public void TryParse_EmptyArray_ReturnsNull()
    {
        var result = TelemetryParser.TryParse([]);

        Assert.Null(result);
    }
}
