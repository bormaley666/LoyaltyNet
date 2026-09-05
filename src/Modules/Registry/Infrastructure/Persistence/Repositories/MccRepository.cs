using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyNet.Modules.Registry.Infrastructure.Persistence.Repositories;

/// <summary>
/// ctor
/// </summary>
/// <param name="db"></param>
public sealed class MccRepository(RegistryDbContext db) : IMccRepository
{
    /// <inheritdoc/>
    public Task<bool> ExistsByCodeAsync(MccCode code, CancellationToken cancellationToken = default)
    {
        return db.Mcc.Where(m => m.Code == code && m.ValidTo == null)
            .AnyAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Mcc?> GetByCodeAsync(MccCode code, CancellationToken cancellationToken = default)
    {
        return db.Mcc.Where(m => m.Code == code && m.ValidTo == null).
            FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public void Add(Mcc mcc)
    {
        db.Mcc.Add(mcc);
    }

    /// <inheritdoc/>
    public void AddRange(IEnumerable<Mcc> mcc)
    {
        db.Mcc.AddRange(mcc);
    }
}
