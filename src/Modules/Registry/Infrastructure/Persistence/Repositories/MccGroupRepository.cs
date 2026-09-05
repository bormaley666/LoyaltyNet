using System;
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
public sealed class MccGroupRepository(RegistryDbContext db) : IMccGroupRepository
{
    /// <inheritdoc/>
    public Task<bool> ExistsByCodeAsync(MccGroupCode code, CancellationToken cancellationToken = default)
    {
        return db.Groups
            .AnyAsync(c => c.Code == code && c.ValidTo == null, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MccGroup?> GetByCodeAsync(MccGroupCode code, CancellationToken cancellationToken = default)
    {
        return db.Groups
            .Include(c => c.Mcc.Where(m => m.ValidTo == null))
            .Where(c => c.Code == code && c.ValidTo == null)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public void Add(MccGroup group)
    {
        ArgumentNullException.ThrowIfNull(group);

        db.Groups.Add(group);
    }
}
