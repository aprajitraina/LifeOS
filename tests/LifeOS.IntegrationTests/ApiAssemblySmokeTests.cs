using LifeOS.API;

namespace LifeOS.IntegrationTests;

/// <summary>
/// Thin integration smoke tests; expand with WebApplicationFactory and Testcontainers when endpoints and data stores land.
/// </summary>
public sealed class ApiAssemblySmokeTests
{
    [Fact]
    public void LifeOS_API_assembly_loads()
    {
        _ = typeof(ApiAssemblyMarker);
        Assert.True(true);
    }
}
