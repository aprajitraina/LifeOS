namespace BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// Transaction boundary abstraction for EF Core or other persistence stacks.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Persists pending changes atomically.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
