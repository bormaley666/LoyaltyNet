using System;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Application.Dtos;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Shared.Pagination;

namespace LoyaltyNet.Modules.Registry.Application.Queries.GetMccPagedList;

/// <summary>
/// Обработчик <see cref="GetMccPagedListQuery"/>
/// </summary>
/// <param name="repository"></param>
public sealed class GetMccPagedListQueryHandler(IMccQueryRepository repository) : IQueryHandler<GetMccPagedListQuery, IPagedList<MccDto>>
{
    /// <inheritdoc/>
    public async Task<IPagedList<MccDto>> HandleAsync(GetMccPagedListQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var pagedMcc = await repository.GetPagedListAsync(query.PageIndex, query.PageSize, query.SearchQuery, cancellationToken);

        return pagedMcc.ToDtoPagedList();
    }
}
