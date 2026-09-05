using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Application.Dtos;
using LoyaltyNet.Modules.Registry.Domain.Repositories;

namespace LoyaltyNet.Modules.Registry.Application.Queries.GetMccList;

/// <summary>
/// Обработчик <see cref="GetMccListQuery"/>
/// </summary>
/// <param name="repository"></param>
public sealed class GetMccListQueryHandler(IMccQueryRepository repository) : IQueryHandler<GetMccListQuery, IList<MccDto>>
{
    /// <inheritdoc/>
    public async Task<IList<MccDto>> HandleAsync(GetMccListQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var mccs = await repository.GetAllAsync(query.SearchQuery, cancellationToken);

        return mccs.ToDtoList();
    }
}
