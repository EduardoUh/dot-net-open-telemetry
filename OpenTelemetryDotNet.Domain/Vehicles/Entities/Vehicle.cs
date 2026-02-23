namespace OpenTelemetryDotNet.Domain.Vehicles.Entities;

public class Vehicle : BaseDomainModel
{
    public string Model { get; set; } = default!;
    public int Year { get; set; }
    public string Plates { get; set; } = default!;
}
