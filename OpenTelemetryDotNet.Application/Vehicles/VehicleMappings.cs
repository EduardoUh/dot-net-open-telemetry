using OpenTelemetryDotNet.Application.Vehicles.DTOs;
using OpenTelemetryDotNet.Domain.Vehicles.Entities;

namespace OpenTelemetryDotNet.Application.Vehicles;

public static class VehicleMappings
{
    public static Vehicle ToVehicleEntity(this CreateVehicleDTO createVehicleDTO)
    {
        return new Vehicle
        {
            Model = createVehicleDTO.Model,
            Plates = createVehicleDTO.Plates,
            Year = createVehicleDTO.Year,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Vehicle ToVehicleEntity(this UpdateVehicleDTO updateVehicleDTO)
    {
        return new Vehicle
        {
            Id = updateVehicleDTO.Id,
            Plates = updateVehicleDTO.Plates,
        };
    }

    public static VehicleDTO ToVehicleDTO(this Vehicle vehicle)
    {
        return new VehicleDTO(vehicle.Id, vehicle.Year, vehicle.Model, vehicle.Plates);
    }
}
