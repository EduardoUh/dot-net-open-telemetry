namespace OpenTelemetryDotNet.Application.Vehicles.DTOs;

public sealed record class CreateVehicleDTO
(
    string Model,
    int Year,
    string Plates
);
