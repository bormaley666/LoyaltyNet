using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.Mediator;

/// <inheritdoc/>
internal sealed class CommandMediator(IServiceProvider serviceProvider) : ICommandMediator
{
    private static readonly ConcurrentDictionary<Type, ICommandHandlerWrapper> _voidWrappers = new();
    private static readonly ConcurrentDictionary<Type, object> _resultWrappers = new();

    /// <inheritdoc/>
    public Task SendAsync(ICommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var commandType = command.GetType();

        var wrapper = _voidWrappers.GetOrAdd(
            commandType,
            static type => (ICommandHandlerWrapper) Activator.CreateInstance(typeof(CommandHandlerWrapperImpl<>).MakeGenericType(type))!
        );

        return wrapper.HandleAsync(command, serviceProvider, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var commandType = command.GetType();

        var wrapper = (ICommandHandlerWrapper<TResult>) _resultWrappers.GetOrAdd(
            commandType,
            static type => Activator.CreateInstance(typeof(CommandHandlerWrapperImpl<,>).MakeGenericType(type, typeof(TResult)))!
        );

        return wrapper.HandleAsync(command, serviceProvider, cancellationToken);
    }

    private interface ICommandHandlerWrapper
    {
        public Task HandleAsync(ICommand command, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    private sealed class CommandHandlerWrapperImpl<TCommand> : ICommandHandlerWrapper
        where TCommand : ICommand
    {
        public Task HandleAsync(ICommand command, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();

            return handler.HandleAsync((TCommand) command, cancellationToken);
        }
    }

    private interface ICommandHandlerWrapper<TResult>
    {
        public Task<TResult> HandleAsync(ICommand<TResult> command, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    private sealed class CommandHandlerWrapperImpl<TCommand, TResult> : ICommandHandlerWrapper<TResult>
        where TCommand : ICommand<TResult>
    {
        public Task<TResult> HandleAsync(ICommand<TResult> command, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResult>>();

            return handler.HandleAsync((TCommand) command, cancellationToken);
        }
    }
}
