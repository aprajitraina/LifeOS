namespace BuildingBlocks.Domain.Events;

/// <summary>
/// Marker for domain events raised inside a bounded context. Prefer immutable payloads.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// UTC timestamp for ordering, idempotency keys, and analytics pipelines.
    /// </summary>
    DateTime OccurredOnUtc { get; }
}
