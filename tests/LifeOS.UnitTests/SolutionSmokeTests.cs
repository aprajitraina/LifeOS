using BuildingBlocks.Domain.Entities;
using LifeOS.API;

namespace LifeOS.UnitTests;

/// <summary>
/// Fast smoke checks that shared primitives and the API host assembly resolve correctly.
/// </summary>
public sealed class SolutionSmokeTests
{
    [Fact]
    public void BuildingBlocks_entity_base_type_is_reachable()
    {
        _ = typeof(EntityBase);
        Assert.True(true);
    }

    [Fact]
    public void Api_assembly_marker_is_reachable()
    {
        _ = typeof(ApiAssemblyMarker);
        Assert.True(true);
    }
}
