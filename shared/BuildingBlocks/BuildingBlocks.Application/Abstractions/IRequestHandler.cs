namespace BuildingBlocks.Application.Abstractions;

/// <summary>
/// Application service entry point for handling a request with a typed response.
/// </summary>
/// <typeparam name="TRequest">Request type.</typeparam>
/// <typeparam name="TResponse">Response type.</typeparam>
public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Executes the use case represented by <paramref name="request"/>.
    /// </summary>
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken = default);
}
