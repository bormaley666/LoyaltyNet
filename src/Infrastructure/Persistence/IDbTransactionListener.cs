using System.Data.Common;

namespace LoyaltyNet.Infrastructure.Persistence;

/// <summary>
/// 
/// </summary>
public interface IDbTransactionListener
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="transaction"></param>
    public void OnTransactionStarted(DbTransaction transaction);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="transaction"></param>
    public void OnTransactionCompleted(DbTransaction transaction);
}
