using FluentResults;
using LoyaltyNet.Infrastructure.Mediator.Abstractions;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Application.Commands.CreateMcc;

public sealed class CreateMccCommand : ICommand<Result>
{
    public CreateMccCommand(MccCode code, string name)
    {
        Code = code;
        Name = name;
    }

    public MccCode Code { get; }    

    public string Name { get; }
}
