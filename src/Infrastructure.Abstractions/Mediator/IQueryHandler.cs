using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Mediator.Abstractions;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TQuery"></typeparam>
/// <typeparam name="TResult"></typeparam>
public interface IQueryHandler<in TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="query">Запрос</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
