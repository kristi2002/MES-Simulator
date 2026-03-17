using MES.Simulator.Application.DTOs;
using MES.Simulator.Application.ViewModels;
using MES.Simulator.Domain.Entities;

namespace MES.Simulator.Application.Mapping;

public static class TelemetryMapping
{
    public static TelemetryReading ToEntity(this TelemetryDto dto) => new()
    {
        MachineId = dto.MachineId,
        Timestamp = dto.Timestamp,
        Temperature = dto.Temperature,
        Pressure = dto.Pressure,
        Vibration = dto.Vibration,
        Speed = dto.Speed,
        Status = dto.Status
    };

    public static TelemetryDto ToDto(this TelemetryReading entity) => new()
    {
        MachineId = entity.MachineId,
        Timestamp = entity.Timestamp,
        Temperature = entity.Temperature,
        Pressure = entity.Pressure,
        Vibration = entity.Vibration,
        Speed = entity.Speed,
        Status = entity.Status
    };

    public static TelemetryViewModel ToViewModel(this TelemetryDto dto) => new()
    {
        MachineId = dto.MachineId,
        Timestamp = dto.Timestamp,
        Temperature = dto.Temperature,
        Pressure = dto.Pressure,
        Vibration = dto.Vibration,
        Speed = dto.Speed,
        Status = dto.Status
    };
}
