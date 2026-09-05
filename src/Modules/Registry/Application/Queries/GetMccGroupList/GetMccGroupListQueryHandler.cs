using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Application.Dtos;
using LoyaltyNet.Modules.Registry.Domain.Repositories;

namespace LoyaltyNet.Modules.Registry.Application.Queries.GetMccGroupList;

/// <summary>
/// Обработчик <see cref="GetMccGroupListQuery"/>
/// </summary>
/// <param name="repository"></param>
public sealed class GetMccGroupListQueryHandler(IMccGroupQueryRepository repository) : IQueryHandler<GetMccGroupListQuery, IList<MccGroupDto>>
{
    /// <inheritdoc/>
    public async Task<IList<MccGroupDto>> HandleAsync(GetMccGroupListQuery query, CancellationToken cancellationToken)
    {
        var groups = await repository.GetAllAsync(cancellationToken);

        return groups.ToDtoList();
    }
}
