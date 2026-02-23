using Microsoft.AspNetCore.Mvc;
using Npgsql;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetryDotNet.Application;
using OpenTelemetryDotNet.Application.Vehicles.Services;
using OpenTelemetryDotNet.Domain.Vehicles.Entities;
using OpenTelemetryDotNet.Infrastructure;

const string ServiceName = "OpenTelemetryDotNet";
const string ServiceVersion = "1.0.0";
var exporterEndpoint = new Uri("http://localhost:4317");
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);


builder.Services.AddOpenTelemetry()
                .ConfigureResource(resource => resource
                .AddService(
                    serviceName: ServiceName,
                    serviceVersion: ServiceVersion,
                    serviceInstanceId: Environment.MachineName
                ))
                .WithTracing(tracing =>
                {
                    tracing.AddAspNetCoreInstrumentation(options =>
                    {
                        options.RecordException = true;

                        options.Filter = ctx => !ctx.Request.Path.StartsWithSegments("/");
                    })
                    .AddNpgsql()
                    .AddSource("Application")
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = exporterEndpoint;
                    });
                })
                .WithMetrics(metrics =>
                {
                    metrics.AddAspNetCoreInstrumentation()
                           .AddRuntimeInstrumentation()
                           .AddOtlpExporter(options =>
                           {
                               options.Endpoint = exporterEndpoint;
                               options.Protocol = OtlpExportProtocol.Grpc;
                           });
                });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/api/v1/vehicles", async ([FromBody] Vehicle vehicle, [FromServices] IVehicleService vehicleService, CancellationToken cancellationToken) =>
{
    var isSuccess = await vehicleService.AddVehicle(vehicle, cancellationToken);

    if (!isSuccess)
        return Results.BadRequest("Vehicle was not created");

    return Results.Created();
})
.WithName("Create vehicle")
.WithOpenApi();

app.Run();
