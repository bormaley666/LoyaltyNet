using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Application.Dtos;
using LoyaltyNet.Shared.Pagination;

namespace LoyaltyNet.Modules.Registry.Application.Queries.GetMccPagedList;

public sealed class GetMccPagedListQuery : IQuery<IPagedList<MccDto>>
{
    public GetMccPagedListQuery(int pageIndex, int pageSize, string? searchQuery)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        SearchQuery = searchQuery;
    }

    public int PageIndex { get; }
    
    public int PageSize { get; }
    
    public string? SearchQuery {  get; }
}
