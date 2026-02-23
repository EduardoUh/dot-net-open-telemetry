using Microsoft.Extensions.DependencyInjection;
using OpenTelemetryDotNet.Application.Vehicles.Services;

namespace OpenTelemetryDotNet.Application;
public static class DependencyContainer
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IVehicleService, VehicleService>();

        return services;
    }
}
