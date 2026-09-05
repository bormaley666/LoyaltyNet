using System.Collections.Generic;
using System.Linq;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Shared.Pagination;

namespace LoyaltyNet.Modules.Registry.Application.Dtos;

internal static class MccDtoMappingExtensions
{
    public static MccDto ToDto(this Mcc mcc)
    {
        return new MccDto(mcc.Code, mcc.Name);
    }

    public static IList<MccDto> ToDtoList(this IEnumerable<Mcc> mccs)
    {
        return [.. mccs.Select(m => m.ToDto())];
    }

    public static IPagedList<MccDto> ToDtoPagedList(this IPagedList<Mcc> pagedMcc)
    {
        var dtos = pagedMcc.Items.ToDtoList();

        return new PagedList<MccDto>(dtos, pagedMcc.PageIndex, pagedMcc.PageSize, pagedMcc.TotalItems);
    }
}
