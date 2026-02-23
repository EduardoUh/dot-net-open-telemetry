using OpenTelemetryDotNet.Domain.Vehicles.Entities;
using OpenTelemetryDotNet.Domain.Vehicles.Persistence;

namespace OpenTelemetryDotNet.Application.Vehicles.Services;
public class VehicleService
(
    IVehicleRepository vehicleRepository
) : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository = vehicleRepository;

    public async Task<bool> AddVehicle(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        if (await _vehicleRepository.ExistsByPlatesAsync(vehicle.Plates, cancellationToken))
        {
            return true;
        }

        vehicle = await _vehicleRepository.CreateAsync(vehicle, cancellationToken);

        if (vehicle.Id < 1)
            return false;

        return true;
    }

    public async Task<Vehicle?> GetVehicleById(int id, CancellationToken cancellationToken = default)
    {
        return await _vehicleRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> UpdateVehicle(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        if (await _vehicleRepository.IsPlateAssinedToADifferentCarAsync(vehicle.Plates, vehicle.Id, cancellationToken))
            return false;

        return await _vehicleRepository.UpdateAsync(vehicle, cancellationToken);
    }
}
