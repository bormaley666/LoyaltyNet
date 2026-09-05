using System.Collections.Generic;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Application.Dtos;

namespace LoyaltyNet.Modules.Registry.Application.Queries.GetMccGroupList;

public sealed class GetMccGroupListQuery : IQuery<IList<MccGroupDto>>;
