using BuildingBlocks.Domain.Events;

namespace BuildingBlocks.Domain.Entities;

/// <summary>
/// Aggregate root: consistency boundary for transactional updates and domain event publication.
/// </summary>
public abstract class AggregateRoot : EntityBase
{
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Events raised by this aggregate that should be dispatched after a successful unit of work.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Records a domain event for later dispatch (for example via outbox or MediatR notifications).
    /// </summary>
    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    /// <summary>
    /// Clears collected events after they have been persisted or published.
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();
}
