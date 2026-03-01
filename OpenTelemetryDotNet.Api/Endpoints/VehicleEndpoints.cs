using Microsoft.AspNetCore.Mvc;
using OpenTelemetryDotNet.Application.Vehicles.DTOs;
using OpenTelemetryDotNet.Application.Vehicles.Services;

namespace OpenTelemetryDotNet.Api.Endpoints;

public static class VehicleEndpoints
{
    public static WebApplication MapVehicleEndpoints(this WebApplication app)
    {
        app.MapPost("/api/v1/vehicles", async ([FromBody] CreateVehicleDTO vehicle, [FromServices] IVehicleService vehicleService, CancellationToken cancellationToken) =>
        {
            var isSuccess = await vehicleService.AddVehicle(vehicle, cancellationToken);

            if (!isSuccess)
                return Results.BadRequest("Vehicle was not created");

            return Results.Created();
        })
        .WithName("Create vehicle")
        .WithOpenApi();

        app.MapPut("/api/v1/vehicles", async ([FromBody] UpdateVehicleDTO vehicle, IVehicleService vehicleService, CancellationToken cancellationToken) =>
        {
            var isSuccess = await vehicleService.UpdateVehicle(vehicle, cancellationToken);

            if (!isSuccess)
                return Results.BadRequest("Vehicle was not updated");

            return Results.Ok();
        })
        .WithName("Update vehicle")
        .WithOpenApi();

        app.MapGet("/api/v1/vehicles/{id:int}", async (int id, IVehicleService vehicleService, CancellationToken cancellationToken) =>
        {
            var vehicle = await vehicleService.GetVehicleById(id, cancellationToken);

            if (vehicle is null)
                return Results.NotFound(vehicle);

            return Results.Ok(vehicle);
        })
        .WithName("Get vehicle by id")
        .WithOpenApi();

        return app;
    }
}
