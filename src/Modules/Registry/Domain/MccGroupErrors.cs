using FluentResults;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Domain;

public static class MccGroupErrors
{
    public static Error NotFound(MccGroupCode code) =>
        new Error($"Категория с кодом '{code}' не найдена")
            .WithMetadata("code", "not_found");

    public static Error MccAlreadyInGroup(MccCode code) =>
        new Error($"MCC '{code}' уже принадлежит категории")
            .WithMetadata("code", "mcc_already_in_category");

    public static Error MccNotInGroup(MccCode mccCode) =>
        new Error($"MCC '{mccCode}' не найден в категории")
            .WithMetadata("code", "mcc_not_in_category");

    public static Error AlreadyExists(MccGroupCode code) =>
        new Error($"Категория с кодом '{code}' уже существует")
            .WithMetadata("code", "already_exists");
}
