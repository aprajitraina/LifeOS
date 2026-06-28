namespace BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// Marker for read-only database access (queries, reporting) separated from write models when CQRS splits evolve.
/// </summary>
public interface IReadOnlySession
{
    /// <summary>
    /// Executes a deferred query when concrete providers (for example EF Core) are registered at the host.
    /// </summary>
    Task<TResult> QueryAsync<TResult>(Func<CancellationToken, Task<TResult>> query, CancellationToken cancellationToken = default);
}
