namespace LifeOS.API;

/// <summary>
/// ASP.NET Core host and composition root: HTTP pipeline, authentication, dependency injection registration,
/// and module wiring for the modular monolith.
/// </summary>
public sealed class ApiAssemblyMarker
{
    /// <summary>
    /// Friendly assembly name for health checks and observability tags.
    /// </summary>
    public static string AssemblyDisplayName =>
        typeof(ApiAssemblyMarker).Assembly.GetName().Name ?? "LifeOS.API";

    private ApiAssemblyMarker()
    {
    }
}
