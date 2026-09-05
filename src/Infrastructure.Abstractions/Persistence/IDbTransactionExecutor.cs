using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Persistence.Abstractions;

/// <summary>
/// 
/// </summary>
public interface IDbTransactionExecutor
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="action"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="action"></param>
    /// <param name="isolationLevel"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task ExecuteInTransactionAsync(Func<Task> action, IsolationLevel isolationLevel, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="action"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="action"></param>
    /// <param name="isolationLevel"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> action, IsolationLevel isolationLevel, CancellationToken cancellationToken = default);
}
