using Dapper;
using OpenTelemetryDotNet.Application.Contracts.Persistence;
using OpenTelemetryDotNet.Domain.Vehicles.Entities;
using OpenTelemetryDotNet.Domain.Vehicles.Persistence;

namespace OpenTelemetryDotNet.Infrastructure.Persistence.Repositories;
public sealed class VehicleRepository
(
    IDbConnectionFactory connectionFactory
) : IVehicleRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    #region Queries
    private const string InsertQuery =
    @"
        INSERT INTO ""Vehicles""(model, year, plates, created_at)
        VALUES(@Model, @Year, @Plates, @CreatedAt)
        RETURNING id;
    ";

    private const string ExistByPlatesQuery =
    @"
        SELECT EXISTS (SELECT 1 FROM ""Vehicles"" WHERE plates = @Plates);
    ";

    private const string GetByIdQuery =
    @"SELECT id, model, plates, year FROM ""Vehicles"" WHERE id = @Id;";

    private const string IsPlateAssingedToADifferentCarQuery =
    @"
        SELECT EXISTS (SELECT 1 FROM ""Vehicles"" WHERE plates = @Plates AND id <> @Id);
    ";

    private const string UpdateQuery =
    @"
        UPDATE ""Vehicles"" SET plates = @Plates WHERE id = @Id;
    ";
    #endregion

    public async Task<Vehicle> CreateAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);

        vehicle.CreatedAt = DateTime.UtcNow;

        var id = await connection.ExecuteScalarAsync<int>(InsertQuery, new
        {
            vehicle.Model,
            vehicle.Year,
            vehicle.Plates,
            vehicle.CreatedAt
        });

        vehicle.Id = id;

        return vehicle;
    }

    public async Task<bool> ExistsByPlatesAsync(string plate, CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(ExistByPlatesQuery, new
        {
            Plates = plate
        });
    }

    public async Task<Vehicle?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<Vehicle>(GetByIdQuery, new
        {
            Id = id
        });
    }

    public async Task<bool> IsPlateAssinedToADifferentCarAsync(string plate, int id, CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(IsPlateAssingedToADifferentCarQuery, new
        {
            Plates = plate,
            Id = id
        });
    }

    public async Task<bool> UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);

        var result = await connection.ExecuteAsync(UpdateQuery, new
        {
            vehicle.Plates,
            vehicle.Id
        });

        return result > 0;
    }
}
