using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetryDotNet.Application.Contracts.Persistence;
using OpenTelemetryDotNet.Domain.Vehicles.Persistence;
using OpenTelemetryDotNet.Infrastructure.Persistence;
using OpenTelemetryDotNet.Infrastructure.Persistence.Repositories;

namespace OpenTelemetryDotNet.Infrastructure;

public static class DependencyContainer
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>(sp =>
        {
            var connectionString = configuration.GetConnectionString("Postgres") ?? throw new Exception("Connection string [Postgres] was not found.");

            return new DbConnectionFactory(connectionString);
        });

        services.AddScoped<IVehicleRepository, VehicleRepository>();

        return services;
    }
}
