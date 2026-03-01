namespace OpenTelemetryDotNet.Application.Vehicles.DTOs;
public sealed record class VehicleDTO
(
    int Id,
    int Year,
    string Model,
    string Plates
);
