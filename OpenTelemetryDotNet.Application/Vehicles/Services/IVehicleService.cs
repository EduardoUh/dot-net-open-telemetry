using OpenTelemetryDotNet.Application.Vehicles.DTOs;

namespace OpenTelemetryDotNet.Application.Vehicles.Services;

public interface IVehicleService
{
    Task<bool> AddVehicle(CreateVehicleDTO vehicle, CancellationToken cancellationToken = default);
    Task<VehicleDTO?> GetVehicleById(int id, CancellationToken cancellationToken = default);
    Task<bool> UpdateVehicle(UpdateVehicleDTO vehicle, CancellationToken cancellationToken = default);
}
