using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;

/// <inheritdoc/>
public class EFCoreUnitOfWork<TContext>(TContext context)
    where TContext : EFCoreContext
{
    /// <inheritdoc/>
    public virtual Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
