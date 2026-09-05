using System;
using System.ComponentModel.DataAnnotations;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Web.Infrastructure.Validation;

/// <summary>
/// Валидатор MCC кода
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
internal sealed class CategoryCodeAttribute : ValidationAttribute
{
    /// <inheritdoc/>
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (!int.TryParse(value.ToString(), out var intValue) || !MccGroupCode.IsValid(intValue))
        {
            return new ValidationResult("Неверное значение кода категории");
        }

        return ValidationResult.Success;
    }
}
