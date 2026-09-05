using System;
using System.Linq;

namespace LoyaltyNet.Shared.Pagination;

/// <summary>
/// 
/// </summary>
public static class CursorPagedListExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TSource"></typeparam>
    /// <typeparam name="TDestination"></typeparam>
    /// <param name="pagedList"></param>
    /// <param name="mapper"></param>
    /// <returns></returns>
    public static ICursorPagedList<TDestination> Map<TSource, TDestination>(
        this ICursorPagedList<TSource> pagedList,
        Func<TSource, TDestination> mapper)
    {
        ArgumentNullException.ThrowIfNull(pagedList);
        ArgumentNullException.ThrowIfNull(pagedList.Items);

        var items = pagedList.Items.Select(mapper).ToArray();

        return new CursorPagedList<TDestination>(items, pagedList.NextPageToken);
    }
}
