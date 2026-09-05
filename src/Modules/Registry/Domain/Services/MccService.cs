using System;
using LoyaltyNet.Modules.Registry.Domain.Entities;

namespace LoyaltyNet.Modules.Registry.Domain.Services;

/// <inheritdoc/>
public sealed class MccService : IMccService
{
    public Mcc UpdateMcc(Mcc mcc, string newName, DateTimeOffset? currentTime = default)
    {
        ArgumentNullException.ThrowIfNull(mcc);

        var timestamp = currentTime ?? DateTimeOffset.UtcNow;

        var newMcc = new Mcc(mcc.Code, newName, mcc.CategoryId, timestamp.AddMicroseconds(1));

        mcc.Deactivate(timestamp);

        return newMcc;
    }
}
