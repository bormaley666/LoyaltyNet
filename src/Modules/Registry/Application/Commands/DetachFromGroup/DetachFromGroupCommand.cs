using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Commands.DetachFromGroup;

public sealed class DetachFromGroupCommand : ICommand<Result>
{
    public DetachFromGroupCommand(MccGroupCode code, MccCode mccCode)
    {
        Code = code;
        MccCode = mccCode;
    }

    public MccGroupCode Code { get; }

    public MccCode MccCode { get; }
}
