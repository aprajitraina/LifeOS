namespace BuildingBlocks.Domain.Events;

/// <summary>
/// Base implementation for domain events with a default occurrence timestamp.
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    /// <inheritdoc />
    public DateTime OccurredOnUtc { get; init; } = DateTime.UtcNow;
}
