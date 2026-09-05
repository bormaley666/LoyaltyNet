using System;
using LoyaltyNet.Modules.Registry.Domain.Entities;

namespace LoyaltyNet.Modules.Registry.Domain.Services;

public interface IMccService
{
    public Mcc UpdateMcc(Mcc mcc, string newName, DateTimeOffset? currentTime = default);
}
