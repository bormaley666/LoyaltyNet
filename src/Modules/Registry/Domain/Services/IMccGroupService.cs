using System;
using System.Collections.Generic;
using FluentResults;
using LoyaltyNet.Modules.Registry.Domain.Entities;

namespace LoyaltyNet.Modules.Registry.Domain.Services;

/// <summary>
/// Сервис категорий
/// </summary>
public interface IMccGroupService
{
    /// <summary>
    /// Обновление категории
    /// </summary>
    /// <param name="group"></param>
    /// <param name="name"></param>
    /// <param name="description"></param>
    /// <param name="currentTime"></param>
    /// <returns></returns>
    public MccGroup Update(MccGroup group, string name, string? description, DateTimeOffset? currentTime = default);
    
    /// <summary>
    /// Деактивация категории
    /// </summary>
    /// <param name="group"></param>
    /// <param name="currentTime"></param>
    /// <returns></returns>
    public IList<Mcc> Deactivate(MccGroup group, DateTimeOffset? currentTime = default);

    /// <summary>
    /// Добавление MCC в категорию
    /// </summary>
    /// <param name="group"></param>
    /// <param name="mcc"></param>
    /// <param name="currentTime"></param>
    /// <returns></returns>
    public Result<Mcc> AttachToCategory(MccGroup group, Mcc mcc, DateTimeOffset? currentTime = default);

    /// <summary>
    /// Удаление MCC из категории
    /// </summary>
    /// <param name="group"></param>
    /// <param name="mcc"></param>
    /// <param name="currentTime"></param>
    /// <returns></returns>
    public Result<Mcc> DetachFromCategory(MccGroup group, Mcc mcc, DateTimeOffset? currentTime = default);
}
