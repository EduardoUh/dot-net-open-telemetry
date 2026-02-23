using OpenTelemetryDotNet.Domain.Vehicles.Entities;

namespace OpenTelemetryDotNet.Domain.Vehicles.Persistence;
public interface IVehicleRepository
{
    Task<Vehicle> CreateAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
    Task<Vehicle?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
    Task<bool> ExistsByPlatesAsync(string plate, CancellationToken cancellationToken = default);
    Task<bool> IsPlateAssinedToADifferentCarAsync(string plate, int id, CancellationToken cancellationToken = default);
}
