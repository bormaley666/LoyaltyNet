using System.Collections.Generic;
using System.Linq;
using LoyaltyNet.Modules.Registry.Application.Dtos;

namespace LoyaltyNet.Web.Modules.Registry.Models;

internal static class CategoryModelMapping
{
    public static MccGroupModel ToModel(this MccGroupDto group)
    {
        return new MccGroupModel()
        {
            Code = group.Code.Value,
            Name = group.Name,
            Description = group.Description,
            Mcc = group.Mcc.ToModelList()
        };
    }

    public static IList<MccGroupModel> ToModelList(this IList<MccGroupDto> groups)
    {
        return [.. groups.Select(e => e.ToModel())];
    }
}
