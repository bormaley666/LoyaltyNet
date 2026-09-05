using System.Collections.Generic;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Dtos;

public sealed record MccGroupDto(MccGroupCode Code, string Name, string? Description, IList<MccDto> Mcc);
