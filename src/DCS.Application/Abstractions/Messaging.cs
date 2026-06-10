namespace DCS.Application.Abstractions;

/// <summary>A request (command or query) that yields a <typeparamref name="TResponse"/>.</summary>
public interface IRequest<TResponse>;

/// <summary>Handles a single request type. One handler per feature slice.</summary>
public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}

/// <summary>Dispatches a request to its registered handler. Hand-rolled — MediatR is not used.</summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
