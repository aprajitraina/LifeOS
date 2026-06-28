namespace BuildingBlocks.Infrastructure.Caching;

/// <summary>
/// Port for distributed or in-memory caching without binding modules to Redis-specific APIs.
/// </summary>
public interface ICacheStore
{
    /// <summary>
    /// Retrieves a cached value if present.
    /// </summary>
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes a value with an optional time-to-live.
    /// </summary>
    Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a cached entry.
    /// </summary>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}
