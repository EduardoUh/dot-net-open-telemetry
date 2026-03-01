using OpenTelemetryDotNet.Application.Vehicles.DTOs;
using OpenTelemetryDotNet.Domain.Vehicles.Persistence;

namespace OpenTelemetryDotNet.Application.Vehicles.Services;
public class VehicleService
(
    IVehicleRepository vehicleRepository
) : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository = vehicleRepository;

    public async Task<bool> AddVehicle(CreateVehicleDTO vehicleDTO, CancellationToken cancellationToken = default)
    {
        if (await _vehicleRepository.ExistsByPlatesAsync(vehicleDTO.Plates, cancellationToken))
        {
            return true;
        }

        var vehicle = vehicleDTO.ToVehicleEntity();

        vehicle = await _vehicleRepository.CreateAsync(vehicle, cancellationToken);

        if (vehicle.Id < 1)
            return false;

        return true;
    }

    public async Task<VehicleDTO?> GetVehicleById(int id, CancellationToken cancellationToken = default)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(id, cancellationToken);

        if (vehicle is null)
            return null;

        return vehicle.ToVehicleDTO();
    }

    public async Task<bool> UpdateVehicle(UpdateVehicleDTO vehicleDTO, CancellationToken cancellationToken = default)
    {
        if (await _vehicleRepository.IsPlateAssinedToADifferentCarAsync(vehicleDTO.Plates, vehicleDTO.Id, cancellationToken))
            return false;

        return await _vehicleRepository.UpdateAsync(vehicleDTO.ToVehicleEntity(), cancellationToken);
    }
}
