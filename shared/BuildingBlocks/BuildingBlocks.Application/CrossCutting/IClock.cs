namespace BuildingBlocks.Application.CrossCutting;

/// <summary>
/// Abstraction over system time to keep domain and application code testable and deterministic.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Returns the current instant in UTC.
    /// </summary>
    DateTimeOffset UtcNow { get; }
}
