namespace BuildingBlocks.Domain.Entities;

/// <summary>
/// Base type for all persisted entities. Keeps identity and equality semantics consistent across modules.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Stable identifier for persistence, messaging, and correlation.
    /// </summary>
    public Guid Id { get; protected init; } = Guid.NewGuid();

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is EntityBase other && Id.Equals(other.Id) && GetType() == other.GetType();

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
