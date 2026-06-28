using LifeOS.API;

var builder = WebApplication.CreateBuilder(args);

// Composition root: register MediatR, FluentValidation, Serilog, EF Core, Redis, and module services here.

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet(
        "/health",
        () =>
            Results.Ok(
                new HealthResponse(
                    Service: ApiAssemblyMarker.AssemblyDisplayName,
                    Status: "Healthy")))
    .WithName("HealthCheck");

app.Run();

/// <summary>
/// Lightweight health payload returned to load balancers and Kubernetes probes.
/// </summary>
/// <param name="Service">Logical service name surfaced to operators.</param>
/// <param name="Status">Human-readable health state.</param>
internal sealed record HealthResponse(string Service, string Status);
