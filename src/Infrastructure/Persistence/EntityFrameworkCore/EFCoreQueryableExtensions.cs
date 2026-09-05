using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;

/// <summary>
/// 
/// </summary>
public static class EFCoreQueryableExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static async Task<IPagedList<T>> ToPagedListAsync<T>(this IQueryable<T> source, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
    {
        if (source == null)
        {
            return new PagedList<T>([], pageIndex, pageSize);
        }

        pageSize = Math.Max(pageSize, 1);

        var count = await source.CountAsync(cancellationToken);
        var items = await source.Skip(pageIndex * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PagedList<T>(items, pageIndex, pageSize, count);
    }
}
