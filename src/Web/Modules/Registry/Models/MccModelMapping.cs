using System.Collections.Generic;
using System.Linq;
using LoyaltyNet.Modules.Registry.Application.Dtos;

namespace LoyaltyNet.Web.Modules.Registry.Models;

internal static class MccModelMapping
{
    public static MccModel ToModel(this MccDto mcc)
    {
        return new MccModel()
        {
            Code = mcc.Code.Value,
            Name = mcc.Name
        };
    }

    public static IList<MccModel> ToModelList(this IList<MccDto> mccs)
    {
        return [.. mccs.Select(e => e.ToModel())];
    }
}
