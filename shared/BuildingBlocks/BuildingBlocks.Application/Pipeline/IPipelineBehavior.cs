namespace BuildingBlocks.Application.Pipeline;

/// <summary>
/// Cross-cutting pipeline hook (validation, logging, metrics, transactions) wrapping a request handler.
/// </summary>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : notnull
{
    /// <summary>
    /// Invokes the next delegate in the pipeline after applying cross-cutting concerns.
    /// </summary>
    Task<TResponse> Handle(
        TRequest request,
        Func<CancellationToken, Task<TResponse>> next,
        CancellationToken cancellationToken = default);
}
