namespace LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;

/// <summary>
/// 
/// </summary>
public interface IEFCoreContextEnlistment
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    public void Enlist(EFCoreContext context);
}
