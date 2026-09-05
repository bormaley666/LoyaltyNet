using System;
using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.DistributedLocks.Abstractions;

/// <summary>
/// 
/// </summary>
public interface IDistributedLockManager
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="resource"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<IDistributedLockHandle?> TryAcquireLockAsync(
        string resource,
        TimeSpan? timeout = default,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="resource"></param>
    /// <param name="action"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task PerformActionWithLockAsync(
        string resource,
        Func<Task> action,
        TimeSpan? timeout = default,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="resource"></param>
    /// <param name="action"></param>
    /// <param name="timeout"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<TResult> PerformActionWithLockAsync<TResult>(
        string resource,
        Func<Task<TResult>> action,
        TimeSpan? timeout = default,
        CancellationToken cancellationToken = default);
}
