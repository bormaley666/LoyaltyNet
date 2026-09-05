using System;
using System.Collections.Generic;
using System.Linq;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;
using LoyaltyNet.Shared;

namespace LoyaltyNet.Modules.Registry.Domain.Entities;

/// <summary>
/// MCC-группа
/// </summary>
public sealed class MccGroup : BaseEntity
{
    /// <summary>
    /// EF Core ctor
    /// </summary>
    private MccGroup() { }

    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="code"></param>
    /// <param name="name"></param>
    /// <param name="description"></param>
    /// <param name="mcc"></param>
    /// <param name="validFrom"></param>
    public MccGroup(MccGroupCode code, string name, string? description, List<Mcc> mcc, DateTimeOffset validFrom)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Code = code;
        Name = name.Trim();
        Description = description?.Trim();
        Mcc = mcc;
        ValidFrom = validFrom;
    }

    /// <summary>
    /// Код категории
    /// </summary>
    public MccGroupCode Code { get; private set; } = default!;

    /// <summary>
    /// Наименование категории
    /// </summary>
    public string Name { get; private set; } = default!;

    /// <summary>
    /// Описание категории
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    ///
    /// </summary>
    public DateTimeOffset ValidFrom { get; private set; }

    /// <summary>
    ///
    /// </summary>
    public DateTimeOffset? ValidTo { get; private set; }

    /// <summary>
    /// Список MCC в этой категории
    /// </summary>
    public IReadOnlyCollection<Mcc> Mcc { get; private set; } = default!;

    public bool IsEquivalentTo(string name, string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return Name == name.Trim() && Description == description?.Trim();
    }

    public bool Contains(Mcc mcc)
    {
        return Mcc.Any(m => m.Code == mcc.Code || m == mcc);
    }

    public void Deactivate(DateTimeOffset validTo)
    {
        ThrowIfNotValid();

        ValidTo = validTo;
    }

    private void ThrowIfNotValid()
    {
        if (ValidTo is not null)
        {
            throw new InvalidOperationException("");
        }
    }
}
