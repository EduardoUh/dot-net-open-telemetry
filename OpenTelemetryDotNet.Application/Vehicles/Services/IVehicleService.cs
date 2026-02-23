using OpenTelemetryDotNet.Domain.Vehicles.Entities;

namespace OpenTelemetryDotNet.Application.Vehicles.Services;
public interface IVehicleService
{
    Task<bool> AddVehicle(Vehicle vehicle, CancellationToken cancellationToken = default);
    Task<Vehicle?> GetVehicleById(int id, CancellationToken cancellationToken = default);
    Task<bool> UpdateVehicle(Vehicle vehicle, CancellationToken cancellationToken = default);
}
