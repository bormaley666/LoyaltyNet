using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Commands.DeleteMcc;

public sealed class DeleteMccCommand : ICommand<Result>
{
    public DeleteMccCommand(MccCode code)
    {
        Code = code;
    }

    public MccCode Code { get; }
}
