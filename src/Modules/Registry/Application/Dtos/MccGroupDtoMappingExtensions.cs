using System.Collections.Generic;
using System.Linq;
using LoyaltyNet.Modules.Registry.Domain.Entities;

namespace LoyaltyNet.Modules.Registry.Application.Dtos;

internal static class MccGroupDtoMappingExtensions
{
    public static MccGroupDto ToDto(this MccGroup group)
    {
        return new MccGroupDto(group.Code, group.Name, group.Description, group.Mcc.ToDtoList());
    }

    public static IList<MccGroupDto> ToDtoList(this IEnumerable<MccGroup> groups)
    {
        return [.. groups.Select(m => m.ToDto())];
    }
}
