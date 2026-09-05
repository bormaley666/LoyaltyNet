using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Mediator.Abstractions;

/// <summary>
/// 
/// </summary>
public interface IQueryMediator
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<TResult> SendAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);
}
