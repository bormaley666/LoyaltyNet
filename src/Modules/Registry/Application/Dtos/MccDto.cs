using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Dtos;

/// <summary>
/// MCC
/// </summary>
/// <param name="Code">Код</param>
/// <param name="Name">Наименование</param>
public sealed record MccDto(MccCode Code, string Name);
