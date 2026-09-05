using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyNet.Modules.Registry.Infrastructure.Persistence.Repositories;

/// <inheritdoc/>
public sealed class MccQueryRepository(RegistryDbContext db) : IMccQueryRepository
{
    /// <inheritdoc/>
    public async Task<IList<Mcc>> GetAllAsync(string? searchQuery = null, CancellationToken cancellationToken = default)
    {
        var query = db.Mcc
            .AsNoTracking()
            .Where(m => m.ValidTo == null)
            .OrderBy(m => m.Code);

        return await ApplyFilter(query, searchQuery)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IPagedList<Mcc>> GetPagedListAsync(int pageIndex, int pageSize, string? searchQuery = null, CancellationToken cancellationToken = default)
    {
        var query = db.Mcc
            .AsNoTracking()
            .Where(m => m.ValidTo == null)
            .OrderBy(m => m.Code);

        return await ApplyFilter(query, searchQuery)
            .ToPagedListAsync(pageIndex, pageSize, cancellationToken);
    }

    private static IQueryable<Mcc> ApplyFilter(IQueryable<Mcc> query, string? searchQuery)
    {
        if (searchQuery is not null)
        {
            query = query.Where(e => ((string)e.Code).StartsWith(searchQuery) || EF.Functions.ILike(e.Name, $"%{searchQuery}%"));
        }

        return query;
    }
}
