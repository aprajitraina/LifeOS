namespace BuildingBlocks.Application.Abstractions;

/// <summary>
/// Marker for a request that returns a response. Implementations live in feature modules; dispatchers (for example MediatR) sit at the host edge.
/// </summary>
/// <typeparam name="TResponse">Response payload type.</typeparam>
public interface IRequest<out TResponse>
{
}

/// <summary>
/// Marker for a request without a meaningful payload (fire-and-forget commands).
/// </summary>
public interface IRequest : IRequest<Unit>
{
}

/// <summary>
/// MediatR-compatible stand-in for void responses in generic pipelines.
/// </summary>
public readonly struct Unit : IEquatable<Unit>
{
    /// <summary>
    /// Singleton unit value.
    /// </summary>
    public static Unit Value => default;

    /// <inheritdoc />
    public bool Equals(Unit other) => true;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Unit;

    /// <inheritdoc />
    public override int GetHashCode() => 0;
}
