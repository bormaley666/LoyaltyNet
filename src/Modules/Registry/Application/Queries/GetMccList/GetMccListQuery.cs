using System.Collections.Generic;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Application.Dtos;

namespace LoyaltyNet.Modules.Registry.Application.Queries.GetMccList;

public sealed class GetMccListQuery : IQuery<IList<MccDto>>
{
    public GetMccListQuery(string? searchQuery)
    {
        SearchQuery = searchQuery;
    }

    public string? SearchQuery { get; }
}
