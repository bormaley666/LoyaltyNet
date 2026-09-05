using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyNet.Modules.Registry.Infrastructure.Persistence.Repositories;

/// <inheritdoc/>
public sealed class MccGroupQueryRepository(RegistryDbContext db) : IMccGroupQueryRepository
{
    /// <inheritdoc/>
    public async Task<MccGroup?> GetByCodeAsync(MccGroupCode code, DateTimeOffset? validAt, CancellationToken cancellationToken = default)
    {
        validAt ??= DateTimeOffset.UtcNow;

        return await db.Groups
            .AsNoTracking()
            .Include(c => c.Mcc.Where(m => m.ValidFrom <= validAt &&
                (m.ValidTo == null || m.ValidTo > validAt)))
            .Where(c => c.Code == code &&
                c.ValidFrom <= validAt &&
                (c.ValidTo == null || c.ValidTo > validAt))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IList<MccGroup>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var query = db.Groups
            .AsNoTracking()
            .Include(c => c.Mcc.Where(m => m.ValidTo == null))
            .Where(c => c.ValidTo == null);

        return await query.ToListAsync(cancellationToken);
    }
}
