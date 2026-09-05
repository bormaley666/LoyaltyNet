using System;
using System.Collections.Generic;
using FluentResults;
using LoyaltyNet.Modules.Registry.Domain.Entities;

namespace LoyaltyNet.Modules.Registry.Domain.Services;

/// <inheritdoc/>
public sealed class MccGroupService : IMccGroupService
{
    /// <inheritdoc/>
    public MccGroup Update(MccGroup group, string name, string? description, DateTimeOffset? currentTime = default)
    {
        ArgumentNullException.ThrowIfNull(group);

        var timestamp = currentTime ?? DateTimeOffset.UtcNow;

        var mccs = new List<Mcc>();

        var newCategory = new MccGroup(group.Code, name, description, mccs, timestamp);

        foreach (var mcc in group.Mcc)
        {
            var newMcc = new Mcc(mcc.Code, mcc.Name, newCategory.Id, timestamp);

            mccs.Add(newMcc);
            mcc.Deactivate(timestamp.AddMicroseconds(-1));
        }

        group.Deactivate(timestamp.AddMicroseconds(-1));

        return newCategory;
    }

    /// <inheritdoc/>
    public Result<Mcc> AttachToCategory(MccGroup group, Mcc mcc, DateTimeOffset? currentTime = default)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(mcc);

        var timestamp = currentTime ?? DateTimeOffset.UtcNow;

        if (group.Contains(mcc))
        {
            return MccGroupErrors.MccAlreadyInGroup(mcc.Code);
        }

        var newMcc = new Mcc(mcc.Code, mcc.Name, group.Id, timestamp);

        mcc.Deactivate(timestamp.AddMicroseconds(-1));

        return newMcc;
    }

    /// <inheritdoc/>
    public Result<Mcc> DetachFromCategory(MccGroup group, Mcc mcc, DateTimeOffset? currentTime = default)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(mcc);

        var timestamp = currentTime ?? DateTimeOffset.UtcNow;

        if (!group.Contains(mcc))
        {
            return MccGroupErrors.MccNotInGroup(mcc.Code);
        }

        var newMcc = new Mcc(mcc.Code, mcc.Name, null, timestamp);

        mcc.Deactivate(timestamp.AddMicroseconds(-1));

        return newMcc;
    }

    /// <inheritdoc/>
    public IList<Mcc> Deactivate(MccGroup group, DateTimeOffset? currentTime = default)
    {
        ArgumentNullException.ThrowIfNull(group);

        var timestamp = currentTime ?? DateTimeOffset.UtcNow;

        var mccs = new List<Mcc>();

        foreach (var mcc in group.Mcc)
        {
            var newMcc = new Mcc(mcc.Code, mcc.Name, null, timestamp);
            mccs.Add(newMcc);

            mcc.Deactivate(timestamp);
        }

        group.Deactivate(timestamp);

        return mccs;
    }
}
