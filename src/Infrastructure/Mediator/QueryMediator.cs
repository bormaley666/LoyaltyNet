using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.Mediator;

/// <inheritdoc/>
internal sealed class QueryMediator(IServiceProvider serviceProvider) : IQueryMediator
{
    private static readonly ConcurrentDictionary<Type, object> _wrappers = new();

    /// <inheritdoc/>
    public Task<TResult> SendAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var queryType = query.GetType();

        var wrapper = (IQueryHandlerWrapper<TResult>) _wrappers.GetOrAdd(
            queryType,
            static type => Activator.CreateInstance(typeof(QueryHandlerWrapperImpl<,>).MakeGenericType(type, typeof(TResult)))!
        );

        return wrapper.HandleAsync(query, serviceProvider, cancellationToken);
    }

    private interface IQueryHandlerWrapper<TResult>
    {
        public Task<TResult> HandleAsync(IQuery<TResult> query, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    private sealed class QueryHandlerWrapperImpl<TQuery, TResult> : IQueryHandlerWrapper<TResult>
        where TQuery : IQuery<TResult>
    {
        public Task<TResult> HandleAsync(IQuery<TResult> query, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            var handler = serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResult>>();
            return handler.HandleAsync((TQuery) query, cancellationToken);
        }
    }
}
