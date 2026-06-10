using Microsoft.Extensions.DependencyInjection;

namespace DCS.Application.Abstractions;

/// <summary>
/// Resolves the <see cref="IRequestHandler{TRequest,TResponse}"/> for a request from the scoped
/// service provider and invokes it. Closes the open generic at runtime from the request's type.
/// </summary>
public sealed class Sender(IServiceProvider provider) : ISender
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        dynamic handler = provider.GetRequiredService(handlerType);
        return handler.Handle((dynamic)request, cancellationToken);
    }
}
