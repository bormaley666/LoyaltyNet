using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Mediator.Abstractions;

/// <summary>
/// 
/// </summary>
public interface ICommandMediator
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="command">Команда</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task SendAsync(ICommand command, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="command">Команда</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
}
