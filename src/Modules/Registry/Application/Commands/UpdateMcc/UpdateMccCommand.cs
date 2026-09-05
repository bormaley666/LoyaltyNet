using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Commands.UpdateMcc;

public sealed class UpdateMccCommand : ICommand<Result>
{
    public UpdateMccCommand(MccCode code, string newName)
    {
        Code = code;
        NewName = newName;
    }

    public MccCode Code { get; }
    
    public string NewName { get; }
}
