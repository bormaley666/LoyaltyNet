using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Mediator.Abstractions;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TCommand"></typeparam>
public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
