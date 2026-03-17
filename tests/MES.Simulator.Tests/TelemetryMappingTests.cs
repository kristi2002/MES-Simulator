using MES.Simulator.Application.DTOs;
using MES.Simulator.Application.Mapping;
using MES.Simulator.Domain.Entities;
using Xunit;

namespace MES.Simulator.Tests;

public class TelemetryMappingTests
{
    [Fact]
    public void ToEntity_RoundTripsCorrectly()
    {
        var dto = new TelemetryDto
        {
            MachineId = "M1",
            Timestamp = new DateTime(2025, 3, 17, 12, 0, 0, DateTimeKind.Utc),
            Temperature = 55.5,
            Pressure = 2.5,
            Vibration = 0.02,
            Speed = 750,
            Status = "WARNING"
        };

        var entity = dto.ToEntity();
        var backToDto = entity.ToDto();

        Assert.Equal(dto.MachineId, backToDto.MachineId);
        Assert.Equal(dto.Timestamp, backToDto.Timestamp);
        Assert.Equal(dto.Temperature, backToDto.Temperature);
        Assert.Equal(dto.Pressure, backToDto.Pressure);
        Assert.Equal(dto.Vibration, backToDto.Vibration);
        Assert.Equal(dto.Speed, backToDto.Speed);
        Assert.Equal(dto.Status, backToDto.Status);
    }

    [Fact]
    public void ToViewModel_MapsAllFields()
    {
        var dto = new TelemetryDto
        {
            MachineId = "M3",
            Timestamp = new DateTime(2025, 3, 17, 14, 30, 0, DateTimeKind.Utc),
            Temperature = 72.0,
            Pressure = 3.0,
            Vibration = 0.15,
            Speed = 900,
            Status = "ERROR"
        };

        var vm = dto.ToViewModel();

        Assert.Equal(dto.MachineId, vm.MachineId);
        Assert.Equal(dto.Timestamp, vm.Timestamp);
        Assert.Equal(dto.Temperature, vm.Temperature);
        Assert.Equal(dto.Pressure, vm.Pressure);
        Assert.Equal(dto.Vibration, vm.Vibration);
        Assert.Equal(dto.Speed, vm.Speed);
        Assert.Equal(dto.Status, vm.Status);
    }

    [Fact]
    public void ToEntity_FromEntity_ToDto_PreservesData()
    {
        var entity = new TelemetryReading
        {
            Id = 1,
            MachineId = "M5",
            Timestamp = DateTime.UtcNow,
            Temperature = 30,
            Pressure = 1.5,
            Vibration = 0.01,
            Speed = 200,
            Status = "IDLE"
        };

        var dto = entity.ToDto();
        var vm = dto.ToViewModel();

        Assert.Equal(entity.MachineId, vm.MachineId);
        Assert.Equal(entity.Temperature, vm.Temperature);
        Assert.Equal(entity.Status, vm.Status);
    }
}
